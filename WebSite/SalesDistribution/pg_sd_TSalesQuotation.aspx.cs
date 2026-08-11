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
using CrystalDecisions.Shared;
using AjaxControlToolkit;
using System.Text.RegularExpressions;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TSalesQuotation : System.Web.UI.Page
    {
        //*** Replace SD_TSaleQuotation With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_DentaSoft.WS_Reports objWS_Report;

        const byte pconstDataSet_Table_SaleQuotation = 0;
        const byte pconstDataSet_Table_SD_tsalequotationdetail = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SaleQuotationDetailID = "SaleQuotationDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_SaleQuotationID = "SaleQuotationID";
        const string pconst_grdItemInformation_ModuleDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_ModuelReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item#";
        const string pconst_grdItemInformation_Item1 = "Item1#";
        const string pconst_grdItemInformation_NA = "NA";
        const string pconst_grdItemInformation_AdditionalDescription = "AdditionalDescription";
        const string pconst_grdItemInformation_AdditionalDescription1 = "AdditionalDescription1";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_Decimal_Allowed = "DecimalAllowed";
        const string pconst_grdItemInformation_QuotationUnits = "Units#";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_PriceListCode = "PriceListCode@";
        const string pconst_grdItemInformation_PriceList = "PriceList$$";
        const string pconst_grdItemInformation_Rate = "Rate#";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_Amount = "Amount";
        //GROUP TCD COLUMNS
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        const string pconst_grdItemInformation_NetRate = "NetRate";
        //GROUP TCD COLUMNS
        const string pconst_grdItemInformation_GroupTCDID = "GroupTCDID";
        const string pconst_grdItemInformation_GroupTCDCode = "GroupTCDCode@";
        const string pconst_grdItemInformation_GroupTCD = "GroupTCD$$";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdItemInformation_CustomerBranchCode = "CustomerBranchCode@";
        const string pconst_grdItemInformation_CustomerBranch = "CustomerBranch$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const string pconst_grdItemInformation_RequiredDate_TextBoxID = "txtRequiredDate";
        const string pconst_grdItemInformation_RequiredDate_CalenderID = "calRequiredDate";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_SaleQuotationDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_SaleQuotationID = 5;
        const int pconst_grdItemInformation_ColIndex_ModuleDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_ModuleReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 9;
        const int pconst_grdItemInformation_ColIndex_ItemID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 11;
        const int pconst_grdItemInformation_ColIndex_Item = 12;
        const int pconst_grdItemInformation_ColIndex_Item1 = 13;
        const int pconst_grdItemInformation_ColIndex_NA = 14;
        const int pconst_grdItemInformation_ColIndex_AdditionalDescription = 15;
        const int pconst_grdItemInformation_ColIndex_AdditionalDescription1 = 16;
        const int pconst_grdItemInformation_ColIndex_UOMID = 17;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 18;
        const int pconst_grdItemInformation_ColIndex_UOM = 19;
        const int pconst_grdItemInformation_ColIndex_Decimal_Allowed = 20;
        const int pconst_grdItemInformation_ColIndex_Quantity = 21;
        const int pconst_grdItemInformation_ColIndex_PriceListID = 22;
        const int pconst_grdItemInformation_ColIndex_PriceListCode = 23;
        const int pconst_grdItemInformation_ColIndex_PriceList = 24;
        const int pconst_grdItemInformation_ColIndex_Rate = 25;
        const int pconst_grdItemInformation_ColIndex_StandardCost = 26;
        const int pconst_grdItemInformation_ColIndex_Amount = 27;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 28;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 29;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 30;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 31;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 32;
        const int pconst_grdItemInformation_ColIndex_NetRate = 33;
        const int pconst_grdItemInformation_ColIndex_GroupTCDID = 34;
        const int pconst_grdItemInformation_ColIndex_GroupTCDCode = 35;
        const int pconst_grdItemInformation_ColIndex_GroupTCD = 36;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 37;
        const int pconst_grdItemInformation_ColIndex_CustomerBranchID = 38;
        const int pconst_grdItemInformation_ColIndex_CustomerBranchCode = 39;
        const int pconst_grdItemInformation_ColIndex_CustomerBranch = 40;
        const int pconst_grdItemInformation_ColIndex_Remark = 41;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 42;
        const int pconst_grdItemInformation_ColIndex_Createdby = 43;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 44;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 45;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 46;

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
        const string pconst_grdInvoiceTCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_TCDType = 5;
        const int pconst_grdInvoiceTCD_ColIndex_HasEffectOnNetRate = 6;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 7;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 8;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 9;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 10;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 12;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 13;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 14;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 17;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 19;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 22;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 23;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 24;
        //******

        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Common objWS_Common;

        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvStatus.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvQuotationNo.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvQuotationDate.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvSaleOrganization.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvRefDocNumber.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                rqfvRefDocNumber_GetDetail.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                //rqfvRefDocType_GetDetail.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString();
                rqfvReasonType.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();

                //rqfvDelivery.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvPayment.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvPrice.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvValidity.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                //rqfvDirectorOfSales.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
                //rqfvSalesMgr.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvOfficeMgr.ErrorMessage = (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["SD_TSaleQuotation_DataSet"] as DataSet) == null ? null : (Session["SD_TSaleQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TSaleQuotation_DataSet"] == null ? null : (Session["SD_TSaleQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                Set_Navigate_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            //if (Session["SD_TSaleOrderdetail_Dataset"] != null && Session["SD_TSaleOrder_DataSet"] != null)
            //{
            //    if (Convert.ToByte(((Session["SD_TSaleOrder_DataSet"]) as DataSet).Tables[pconstDataSet_Table_SaleOrder].Rows[pvarDataSet_RowCounter]["StatusID"].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)
            //        || (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh) && cmbAmendmentNo.Items.Count > 0))
            //    {
            //        txtCustomerCode.ReadOnly = true;
            //        imgbtnSupplier.Enabled = false;
            //        cmbCurrency.Enabled = false;
            //        txtExchangerate.ReadOnly = true;
            //    }
            //    else
            //    {
            //        txtSupplierCode.ReadOnly = false;
            //        imgbtnSupplier.Enabled = true;
            //        cmbCurrency.Enabled = true;
            //        txtExchangerate.ReadOnly = false;
            //    }
            //}

            if ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) || ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) && cmbAmendmentNo.Items.Count > 0))
            {
                cmbRefDocType.Enabled = false;
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
                btnGetDetail.Enabled = false;
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
            }
            else
            {
                cmbRefDocType.Enabled = true;
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = true;
                btnGetDetail.Enabled = true;
                cmbCustomerType.Enabled = true;
                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                txtCustomerName.ReadOnly = false;
                imgbtnCustomerName.Enabled = true;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                ViewState["RecordToBeDeleted"] = false;

                ViewState["SaleQuotationID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SaleQuotationID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["NumberingSystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();

                hdfSaleOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSaleOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSaleOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                hdfDistributionChannelID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();

                txtQuotationNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpQuotationDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //Set_Calendar_Property(txtQuotationDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EntryDate"]));
                hdfCustomerInquiryValidTill.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerInquiryValidTill"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                cmbAmendmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"] == DBNull.Value)
                {
                    dtpEffectiveTill.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveTill.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
                    //Set_Calendar_Property(txtEffectiveTill, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"]));
                }

                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();

                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferanceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();

                ViewState["ProperReference_GetDetail"] = true;

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
                }

                hdfDirectorOfSalesID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeID"].ToString();
                txtDirectorOfSalesCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeCode"].ToString();
                txtDirectorOfSales.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployee"].ToString();

                hdfSalesMgrID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeID"].ToString();
                txtSalesMgrCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeCode"].ToString();
                txtSalesMgr.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployee"].ToString();

                hdfOfficeMgrID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeID"].ToString();
                txtOfficeMgrCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeCode"].ToString();
                txtOfficeMgr.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployee"].ToString();

                hdfSalesManID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtSalesMan.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtSalesManDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Employee"].ToString();

                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                }
                else
                {
                    txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                }

                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();

                hdfCustomerBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranchDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();

                txtContactPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();

                hdfReasonTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();
                txtReasonTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtReasonType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();

                hdfPriceListID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();
                txtPriceList.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PriceListCode"].ToString();
                txtPriceListDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PriceList"].ToString();

                if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                {
                    txtPriceList.ReadOnly = true;
                    imgbtnPriceList.Enabled = false;
                    txtPriceList.TabIndex = -1;
                }
                else
                {
                    txtPriceList.ReadOnly = false;
                    imgbtnPriceList.Enabled = true;
                    txtPriceList.TabIndex = 32;
                }

                hdfPaytermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTerm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTermDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();

                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCD.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                }

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtSubject.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Subject"].ToString();

                txtDelivery.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Delivery"].ToString();
                txtPayment.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Payment"].ToString();
                txtPrice.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Price"].ToString();
                txtValidity.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Validity"].ToString();

                cmbRefDocType.Enabled = true;
                //if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    lblRefDocNo.Font.Bold = false;
                //    rqfvRefDocNumber.Enabled = false;
                //    rqfvRefDocNumber_GetDetail.Enabled = false;
                //    txtRefDocNo.ReadOnly = true;
                //    imgbtnRefDocNo.Enabled = false;
                //}
                //else
                //{
                //    lblRefDocNo.Font.Bold = true;
                //    rqfvRefDocNumber.Enabled = true;
                //    rqfvRefDocNumber_GetDetail.Enabled = true;
                //    txtRefDocNo.ReadOnly = false;
                //    imgbtnRefDocNo.Enabled = true;
                //}

                SetCustomerControl();
                ActivateRelatedButtons();
                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    cmbCustomerType.Enabled = false;
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerName.Enabled = false;
                    txtCustomerName.ReadOnly = true;
                }

                if ((Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize) || (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.ShortClose) || cmbAmendmentNo.Items.Count > 0)
                {
                    cmbCustomerType.Enabled = false;
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerName.Enabled = false;
                    txtCustomerName.ReadOnly = true;
                }

                ViewState["Detail_Info_Changed"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = null;

                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue);
                    Set_Amendment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count.ToString());
                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count.ToString());
                }

                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtSuspenseAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, pnlTCDAmount);

                currencyChange();
                SetReferenceDocument();
                Set_Control_Status_Wise();
                ActivateRelatedButtons();
                Set_Blank_Values();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion


        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["SD_TSaleQuotation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtQuotationNo.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SaleQuotationID"] = Convert.ToInt32(ViewState["SaleQuotationID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ReferenceID"] = Convert.ToInt32(ViewState["ReferenceID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["NumberingSystemID"] = cmbNumberingType.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);

                if (dtpEffectiveTill.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEffectiveTill.SelectedDate.ToString()));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = cmbRefDocType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocID"] = hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value;

                if (txtRefDocDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["RefDocDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSaleOrganizationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PriceListCode"] = txtPriceList.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PriceList"] = txtPriceListDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PriceListID"] = hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSaleOrganization.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannelID"] = hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"] = txtDistributionChannelCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannel.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtSalesMan.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Employee"] = txtSalesManDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeID"] = hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeCode"] = txtSalesMgrCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployee"] = txtSalesMgr.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeID"] = hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeCode"] = txtDirectorOfSalesCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployee"] = txtDirectorOfSales.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeID"] = hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeCode"] = txtOfficeMgrCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployee"] = txtOfficeMgr.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"] = cmbCustomerType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;

                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerName.Text;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranchCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranchDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtReasonTypeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtReasonType.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTerm.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTermDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCD.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtNetAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text.Trim());

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, pnlTCDAmount);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Subject"] = txtSubject.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Delivery"] = txtDelivery.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Payment"] = txtPayment.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Price"] = txtPrice.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Validity"] = txtValidity.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeID"] = hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeCode"] = txtDirectorOfSalesCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployee"] = txtDirectorOfSales.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeID"] = hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeCode"] = txtOfficeMgrCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployee"] = txtOfficeMgr.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeID"] = hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeCode"] = txtSalesMgrCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployee"] = txtSalesMgr.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["SD_TSaleQuotation_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.LoginLanguageID, false);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSaleQuotationID, int varReferenceID, short varRefDocSoftwareSubComponentID, int varRefDocID, int varRefDocReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_TSalesQuotationdetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TSalesQuotationdetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varSaleQuotationID == 0 && varRefDocID == 0)
                {
                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    Session["SD_TSalesQuotationdetail_Dataset_Original"] = (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_TSaleQuotation_Search_Detail_Information(varReferenceID, 0, varSaleQuotationID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varSituationID);
                    Session["SD_TSalesQuotationdetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TSalesQuotationdetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    // to set serial number
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSaleQuotationID, int varReferenceID, short varRefDocSoftwareSubComponentID, int varRefDocID, int varRefDocReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varSaleQuotationID, varReferenceID, varRefDocSoftwareSubComponentID, varRefDocID, varRefDocReferenceID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                    grdItemInformation.DataSource = (DataSet)Session["SD_TSalesQuotationdetail_Dataset"];
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                ViewState["RecordToBeDeleted"] = false;
                ViewState["SaleQuotationID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;

                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitDescription.Text = "";
                    cmbNumberingType.Items.Clear();

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        txtSaleOrganizationCode.Text = "";
                        txtSaleOrganization.Text = "";
                        hdfSaleOrganizationID.Value = "";
                        txtSaleOrganizationCode.ReadOnly = false;
                        imgbtnSaleOrganization.Enabled = true;
                    }

                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                //*** Screen wise changes
                cmbAmendmentNo.Items.Clear();
                cmbAmendmentNo.SelectedValue = "";

                if (arrArgumentClearPage.GetUpperBound(0) == -1)
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Enabled = true;
                    txtNumberingSystem.Text = "";

                    lblQuotationNo.Font.Bold = true;
                    lblQuotationNo.Font.Italic = true;
                    ViewState["AutomaticNumberingSystem"] = false;
                    rqfvQuotationNo.Enabled = true;
                }

                txtQuotationNo.Text = "";
                hdfCustomerInquiryValidTill.Value = "";
                txtReferenceEntryNumber.Text = "";
                btnGetDetail.Enabled = true;
                dtpQuotationDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                dtpEffectiveTill.SelectedDate = null;

                //Set_Calendar_Property(txtQuotationDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEffectiveTill, objLogin_Information.ServerDate);

                cmbRefDocType.Enabled = true;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfSalesManID.Value = "";
                txtSalesMan.Text = "";
                txtSalesManDescription.Text = "";

                hdfDirectorOfSalesID.Value = "";
                txtDirectorOfSalesCode.Text = "";
                txtDirectorOfSales.Text = "";

                hdfSalesMgrID.Value = "";
                txtSalesMgrCode.Text = "";
                txtSalesMgr.Text = "";

                hdfOfficeMgrID.Value = "";
                txtOfficeMgrCode.Text = "";
                txtOfficeMgr.Text = "";

                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";

                cmbCustomerType.Enabled = true;
                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                ViewState["ProperReference_GetDetail"] = true;
                txtRemarks.Text = "";
                txtSubject.Text = "";
                txtDelivery.Text = "";
                txtPayment.Text = "";
                txtPrice.Text = "";
                txtValidity.Text = "";

                hdfReasonTypeID.Value = "";
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";

                txtDistributionChannelCode.ReadOnly = false;
                imgbtnDistributionChannel.Enabled = true;

                txtGroupTCD.Text = "";
                txtGroupTCDDescription.Text = "";
                hdfGroupTCDID.Value = "";

                txtPayTerm.Text = "";
                txtPayTermDescription.Text = "";
                hdfPaytermID.Value = "";

                txtPriceList.Text = "";
                txtPriceListDescription.Text = "";
                hdfPriceListID.Value = "";

                txtPriceList.ReadOnly = false;
                imgbtnPriceList.Enabled = true;

                chkSameAsBillingAdd.Checked = false;
                txtRefDocNo.Text = "";
                txtRefDocDate.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                SetCustomerControl();

                txtContactPerson.Text = "";

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Status_Changed();
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";

                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);

                SetReferenceDocument();
                // Set_Customer_And_Branch_Readonly();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;

                ViewState["DataSet_RowCounter"] = -1;
                ViewState["RecordToBeDeleted"] = false;

                Session["SD_TSaleQuotation_DataAdapter"] = null;
                Session["SD_TSaleQuotation_DataSet"] = null;

                ViewState["Set_Edit_Delete_Column"] = true;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = null;

                ActivateRelatedButtons();
                Set_Focus_login_wise();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            DataSet SQL_MyDataSet_Detail_Information;
            DataSet SQL_MyDataSet_Costcenter_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesQuotationdetail_Dataset"];
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Admin = new WS_DentaSoft.WS_Admin();

            try
            {
                // validation for status............
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation), Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] = SQL_MyDataSet_MultiLanguage_Information;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblQuotationDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblQuotationDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // validation for shortclose.......
                //if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
                //{
                //    if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sales_Quotation_Short_Close_Reason, Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value)) == true)
                //    {
                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_Item1, pconst_grdItemInformation_ColIndex_RequiredDate, pconst_grdItemInformation_ColIndex_CustomerBranchID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_RequiredDate, pconst_grdItemInformation_ColIndex_CustomerBranchID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_NA]) == false)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)]) == 0)
                            {
                                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //if ((Convert.ToInt16(ViewState["RefDocType"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocType"].ToString()) != Convert.ToInt16(cmbRefDocType.SelectedValue)) || (ViewState["RefDocNo"].ToString() != txtRefDocNo.Text))
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                {

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RequiredDate] != DBNull.Value)
                        {
                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RequiredDate]).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())).Date)
                            {
                                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    // << Check for item is deactivated or not ...............
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    int varReturnValue = 0;

                    varReturnValue = objWS_SalesDistribution.SD_TSaleQuotation_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue), Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue), Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value), Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))), Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTerm);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceList);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                        //    {
                        //        ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationDate);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                            {
                                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                            {
                                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBillingAddress);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                            {
                                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                    //For SalesPerson
                    if (Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                    //For Director of sales
                    if (Convert.ToInt32(hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectorOfSalesCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectorOfSalesCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                    //For Sales manager
                    if (Convert.ToInt32(hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMgrCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMgrCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                    //For Office manager
                    if (Convert.ToInt32(hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOfficeMgrCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOfficeMgrCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }

                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Customer
                          (BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation,
                          Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                          objLogin_Information.LoginCompanyID,
                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //break;
                        }
                    }


                    // << Check for item is deactivated or not ...............

                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value), 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_QuotationUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString() + " " + varMaximumRate);
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString() + " " + "(" + varMinimumRate + "," + varMaximumRate + ")");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + ",'" + ViewState["SaleQuotationID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + ",'" + ViewState["SaleQuotationID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + ",'" + ViewState["SaleQuotationID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtQuotationNo, txtQuotationNo.ID, imgbtnQuotationNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesMan, txtSalesMan.ID, imgbtnSalesMan.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDirectorOfSalesCode, txtDirectorOfSalesCode.ID, imgbtnDirectorOfSales.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesMgrCode, txtSalesMgrCode.ID, imgbtnSalesMgr.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtOfficeMgrCode, txtOfficeMgrCode.ID, imgbtnOfficeMgr.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTerm, txtPayTerm.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD, txtGroupTCD.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPriceList, txtPriceList.ID, imgbtnPriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode, txtReasonTypeCode.ID, imgbtnReasonType.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sales_Quotation_Short_Close_Reason);

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);

        }
        #endregion

        #region Set_Focus_login_wise()

        protected void Set_Focus_login_wise()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                if (cmbNumberingType.Items.Count == 0 || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else
                {
                    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        Set_Focus_To_Next_Control(cmbNumberingType);
                    }
                }
            }
        }

        #endregion


        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtQuotationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
                }
                else if (dtpQuotationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
                //else if (txtSalesMan.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                //}
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }
            else if (sender == cmbNumberingType)
            {
                if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtQuotationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
                }
                else if (dtpQuotationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
                //else if (txtSalesMan.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                //}
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }
            else if (sender == txtSaleOrganizationCode || sender == imgbtnSaleOrganization)
            {
                if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtQuotationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
                }
                else if (dtpQuotationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
                //else if (txtSalesMan.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                //}
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }
            else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtQuotationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
                }
                else if (dtpQuotationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
                //else if (txtSalesMan.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                //}
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }

            else if (sender == txtQuotationNo || sender == imgbtnQuotationNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtQuotationNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
                }
                else if (dtpQuotationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
            }
            else if (sender == dtpQuotationDate)
            {
                if (dtpQuotationDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }

            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
                //else if (txtSalesMan.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                //}
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
                //else if (txtSalesMan.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                //}
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }
            else if (sender == dtpEffectiveTill)
            {
                if (dtpEffectiveTill.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveTill);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
                //else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //}
                //else if (txtRefDocNo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //}
            }
            else if (sender == txtSalesMan || sender == imgbtnSalesMan)
            {
                if (txtSalesMan.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMan);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }

            }
            else if (sender == txtRefDocNo || sender == imgbtnRefDocNo)
            {
                if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbCustomerType)
            {
                if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomerName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    }
                    else
                    {
                        Set_Focus_To_Next_Control(cmbCurrency);
                    }
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        Set_Focus_To_Next_Control(cmbCurrency);
                    }
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomer)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else if (sender == txtCustomerName)
            {
                if (txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else if (sender == txtCustomerBranchCode || sender == imgbtnCustomerBranch)
            {
                if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }

            else if (sender == cmbBillingAddress)
            {
                if (cmbBillingAddress.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBillingAddress);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }

            else if (sender == cmbDeliveryAdd)
            {
                if (cmbDeliveryAdd.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtExchangeRate);
                }
            }
            else if (sender == txtExchangeRate)
            {
                if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtGroupTCD || sender == imgbtnGroupTCD)
            {
                if (txtGroupTCD.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtPayTerm || sender == imgbtnPayTerm)
            {
                if (txtPayTerm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTerm);
                }
                //else if (txtPriceList.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceList);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }

            else if (sender == txtPriceList || sender == imgbtnPriceList)
            {
                if (txtPriceList.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceList);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtDirectorOfSalesCode || sender == imgbtnDirectorOfSales)
            {
                if (txtDirectorOfSalesCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDirectorOfSalesCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesMgrCode);
                }
            }
            else if (sender == txtSalesMgrCode || sender == imgbtnSalesMgr)
            {
                if (txtSalesMgrCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesMgrCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtOfficeMgrCode);
                }
            }
            else if (sender == txtOfficeMgrCode || sender == imgbtnOfficeMgr)
            {
                if (txtOfficeMgrCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOfficeMgrCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            ViewState["StatusID"] = cmbStatus.SelectedValue;
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            //cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbReportType_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            dtpQuotationDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEffectiveTill.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtQuotationDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEffectiveTill, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            SetCustomerControl();
            SetReferenceDocument();

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnitDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                // test
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSaleOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSaleOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSaleOrganization.Text = objLogin_Information.LoginSalesOrganization;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void Set_Numbering_System_Sales_organization()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblQuotationNo.Font.Bold = true;
                    lblQuotationNo.Font.Italic = true;
                    rqfvQuotationNo.Enabled = true;
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Currency_And_ExchangeRate
        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.Enabled = false;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.Enabled = true;
            }
        }

        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReportType_Top.SelectedValue = cmbReportType.SelectedValue;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
        }

        protected void cmbReportType_Top_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReportType.SelectedValue = cmbReportType_Top.SelectedValue;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint_Top);
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            currencyChange();
            if (txtExchangeRate.ReadOnly == true)
            {
                Set_Focus_To_Next_Control(txtGroupTCD);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
        }

        #endregion

        #region TEXT_CHANGED_EVENTS....

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);

                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                        hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                        txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                        txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                        hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                        txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                        txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                    }
                    Set_Numbering_System_Sales_organization();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblQuotationNo.Font.Bold = true;
                    lblQuotationNo.Font.Italic = true;
                    rqfvQuotationNo.Enabled = true;

                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                    {

                        hdfSaleOrganizationID.Value = "";
                        txtSaleOrganizationCode.Text = "";
                        txtSaleOrganization.Text = "";

                        hdfDistributionChannelID.Value = "";
                        txtDistributionChannelCode.Text = "";
                        txtDistributionChannel.Text = "";
                    }
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferanceID.Value = "";
                    txtRefDocNo.Text = "";
                    txtRefDocDate.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNo.ID, (sender as Control).ID, true);
                }

                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";

                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    currencyChange();
                    hdfCustomerBranchID.Value = "";
                    txtCustomerBranchCode.Text = "";
                    txtCustomerBranchDescription.Text = "";

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
                }

                ViewState["ImageButtonClicked"] = false;
                ViewState["ConfirmationPostBack_OU"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Numbering_Type

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }



        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblQuotationNo.Font.Bold = true;
                lblQuotationNo.Font.Italic = true;
                rqfvQuotationNo.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblQuotationNo.Font.Bold = true;
                lblQuotationNo.Font.Italic = true;
                rqfvQuotationNo.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblQuotationNo.Font.Bold = false;
                lblQuotationNo.Font.Italic = false;
                rqfvQuotationNo.Enabled = false;
            }

            Set_Focus_To_Next_Control(cmbNumberingType);
        }

        #endregion

        #region Image_Button_Click_events

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnQuotationNo_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtQuotationNo.Text.Trim(), true, true, txtQuotationNo.ID, out My_DataRow);

            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                txtQuotationNo.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQuotationNo);
            }
        }

        protected void imgbtnSaleOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrganization_TextChanged(sender, e);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannel_TextChanged(sender, e);
        }

        protected void imgRefDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChanged(sender, e);
        }

        protected void imgbtnSalesMan_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesMan_TextChanged(sender, e);
        }
        protected void imgbtnDirectorOfSales_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDirectorOfSales_TextChanged(sender, e);
        }
        protected void imgbtnSalesMgr_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesMgr_TextChanged(sender, e);
        }
        protected void imgbtnOfficeMgr_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOfficeMgr_TextChanged(sender, e);
        }

        // tab 2
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomername_TextChanged(sender, e);
        }

        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranchCode_OnTextChanged(sender, e);
        }

        protected void imgbtnPayTerm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTerm_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnPriceList_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceList_TextChanged(sender, e);
        }

        protected void imgbtnReasonType_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonTypeCode_TextChanged(sender, e);
        }

        #endregion

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status_Changed();
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
            }
            else
            {
                Set_Focus_To_Next_Control(cmbStatus);
            }
        }

        private void Status_Changed()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                lblReasonType.Font.Bold = true;
                txtReasonTypeCode.Enabled = true;
                imgbtnReasonType.Enabled = true;
                rqfvReasonType.Enabled = true;
                Search_Default_UDT();
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
            }
            else
            {
                hdfReasonTypeID.Value = "";
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";

                lblReasonType.Font.Bold = false;
                txtReasonTypeCode.Enabled = false;
                imgbtnReasonType.Enabled = false;
                rqfvReasonType.Enabled = false;
                //Set_Focus_To_Next_Control(cmbStatus);
            }
        }

        #region Search_DefaultUDT()

        private void Search_Default_UDT()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            // BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sales_Quotation_Short_Close_Reason, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfReasonTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtReasonTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtReasonType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfReasonTypeID.Value = "";
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SaleQuotationID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation + "," + 0 + ")");
            }
            else
            {
                //lnkbtnUploadDocument.Enabled = false;
                //lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTSalesQuotation);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["SaleQuotationID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["Sales_Quotation_Detail_SerialNo"] = 0;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["Detail_Info_Changed"] = false;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();

                    Fill_Combo();

                    Set_Default_Value_In_Controls();

                    Set_Blank_Values();
                    Set_Operation_Button();
                    SetReferenceDocument();
                    ActivateRelatedButtons();
                    ViewState["ProperReference_GetDetail"] = true;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdditionalDescription1].Visible = false;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdditionalDescription1].Visible = true;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                        }
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdditionalDescription1].Visible = false;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    }

                    currencyChange();
                    Set_Focus_login_wise();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtQuotationNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        protected void Set_Blank_Values()
        {
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["CustomerCode"] = txtCustomerCode.Text;
            ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
            ViewState["RefDocNo"] = txtRefDocNo.Text;
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            ViewState["GrossAmount"] = txtGrossAmount.Text;
            ViewState["TotalItemTCDAmount"] = txtTotalItemTCDAmount.Text;
            ViewState["TotalItemDiscountAmount"] = txtTotalItemDiscountAmount.Text;
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out string varSaleQuotationCode, out int varSaleQuotationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            varSaleQuotationID = 0;
            int varError_Number = 0;

            try
            {
                if (varFromAmendment == true)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                }
                varError_Number = objWS_SalesDistribution.SD_TSaleQuotation_Insert(
                                   Convert.ToInt32(hdfOrganizationUnitID.Value),
                                   Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                   Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                   txtQuotationNo.Text, Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))),
                                   Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentNo.SelectedValue) + 1),
                                   Convert.ToDateTime(dtpEffectiveTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEffectiveTill.SelectedDate.ToString()))),
                                   txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                                   Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                                   Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                                   Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                   Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                   Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                                   Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                                   Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                                   Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                   txtCustomerName.Text,
                                   Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                                   Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue),
                                   Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue),
                                   chkSameAsBillingAdd.Checked, txtContactPerson.Text.Trim(),
                                   Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                                   Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                   Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                   Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                                   Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                                   Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                                   Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                                   Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                                   Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                                   Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                                   Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                                   txtRemarks.Text.Trim(), txtSubject.Text.Trim(),
                                   txtDelivery.Text.Trim(), txtPayment.Text.Trim(), txtPrice.Text.Trim(), txtValidity.Text.Trim(),
                                   Convert.ToInt32(hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value),
                                   Convert.ToInt32(hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value),
                                   Convert.ToInt32(hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value),
                                   (bool)ViewState["AutomaticNumberingSystem"], (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet),
                                   (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet),
                                   ((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet).Copy()),
                                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet).Copy()),
                                   ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet)),
                                   varFromAmendment, varFromAuthorized, out varSaleQuotationCode, out varSaleQuotationID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    if (varFromAmendment == false)
                    {
                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["SaleQuotationNo"] = varSaleQuotationCode;
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_Save"] = true;
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                varSaleQuotationCode = "";
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Sql_MyDataSet = (DataSet)Session["SD_TSaleQuotation_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            int varError_Number = 0;

            try
            {
                ////*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TSaleQuotation_Update(
                    (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SaleQuotationID"],
                    (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ReferenceID"],
                    txtQuotationNo.Text, Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                    Convert.ToDateTime(dtpEffectiveTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEffectiveTill.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                    Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                    Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                    Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text,
                    Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                    Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue),
                    Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue),
                    chkSameAsBillingAdd.Checked, txtContactPerson.Text.Trim(),
                    Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                    Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                    Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                    txtRemarks.Text.Trim(), txtSubject.Text.Trim(),
                    txtDelivery.Text.Trim(), txtPayment.Text.Trim(), txtPrice.Text.Trim(), txtValidity.Text.Trim(),
                    Convert.ToInt32(hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value),
                    Convert.ToInt32(hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value),
                    Convert.ToInt32(hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value),
                    (bool)ViewState["AutomaticNumberingSystem"],
                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet), (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet),
                    ((Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet).Copy()),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet).Copy()),
                    (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation)] as DataSet),
                    varFromAuthorized, Convert.ToBoolean(ViewState["RecordToBeDeleted"]));
                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized == true)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        //$$$ If insert into dataset is sucessful
                        Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
                //$$$ If update into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                }
            }
            catch
            {
                varError_Number = -1;
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }

        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TSaleQuotation_DataSet"] as DataSet);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region ShortClose_Record

        protected void ShortClose_Record()
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TSaleQuotation_DataSet"] as DataSet);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseSuccessfully]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected Boolean Check_For_Change()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet Sql_MyDataSet = (DataSet)Session["SD_TSaleQuotation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                if (
                    (Convert.ToBoolean(ViewState["Detail_Info_Changed"]) == true)
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["NumberingSystemID"].ToString().Trim() != cmbNumberingType.SelectedValue
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString().Trim() != txtQuotationNo.Text.Trim()
                || Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["TransactionDate"]) != Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())))
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString().Trim() != txtReferenceEntryNumber.Text.Trim()
                || Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EntryDate"]) != Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())))
                || Convert.ToDateTime(Convert.ToString(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"]) == "" ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EffectiveTo"]) != Convert.ToDateTime(dtpEffectiveTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEffectiveTill.SelectedDate.ToString())))
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString() != txtSaleOrganizationCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString() != txtCustomerBranchCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString() != txtDistributionChannelCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString().Trim() != txtSalesMan.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["DirectOfSalesEmployeeCode"].ToString().Trim() != txtDirectorOfSalesCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["SalesManagerEmployeeCode"].ToString().Trim() != txtSalesMgrCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OfficeManagerEmployeeCode"].ToString().Trim() != txtOfficeMgrCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString().Trim() != cmbCustomerType.SelectedValue.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString().Trim() != txtCustomerCode.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString().Trim() != txtContactPerson.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString().Trim() != txtPayTerm.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString().Trim() != txtGroupTCD.Text.Trim()
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString().Trim() != cmbCurrency.SelectedValue.Trim()
                || Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString().Trim()) != Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim()))
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Remark"].ToString() != txtRemarks.Text
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Subject"].ToString() != txtSubject.Text
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Delivery"].ToString() != txtDelivery.Text
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Payment"].ToString() != txtPayment.Text
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Price"].ToString() != txtPrice.Text
                || Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["Validity"].ToString() != txtValidity.Text
                )
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }

        #endregion

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
                (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ColIndex_ItemID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_ColIndex_ItemID]) != Convert.ToDecimal((Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_ItemID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_ItemID]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_ColIndex_Quantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_ColIndex_Quantity]) != Convert.ToDecimal((Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_Quantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_Quantity]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_ColIndex_Rate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_ColIndex_Rate]) != Convert.ToDecimal((Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_Rate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_Rate]))
            || (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ColIndex_PriceListID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_ColIndex_PriceListID]) != Convert.ToInt32((Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_PriceListID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_PriceListID]))
            || (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ColIndex_GroupTCDID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_ColIndex_GroupTCDID]) != Convert.ToInt32((Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_GroupTCDID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesQuotationdetail_Dataset_Compare"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ColIndex_GroupTCDID]))
                )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varSalesQuotationID = 0;
            int varError_Number = 0;
            string varSaleQuotationCode = "";

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    varError_Number = Insert_Record(true, varFromAuthorized, out varSaleQuotationCode, out varSalesQuotationID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["SaleQuotationID"] = varSalesQuotationID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            //Grid New Code
                            //$$$ If update suceesful then search for detail information again.

                            Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If amend is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation
                        else
                        {
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }

        #region Set_Amendment_Combo

        private void Set_Amendment_Combo(byte varAmendmentno)
        {
            cmbAmendmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentno); i >= 0; i--)
            {
                if (varAmendmentno == 0)
                {
                    cmbAmendmentNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAmendmentNo.SelectedValue = varAmendmentno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbAmendmentNo.SelectedValue;
        }

        #endregion

        protected void cmbAmendmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbAmendmentNo.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {


                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                SqlDataAdapter SQL_MyDataAdapter_Amendmentno = new SqlDataAdapter();
                DataSet Sql_MyDataSet_Amendment = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;


                try
                {
                    SearchResult = objWS_SalesDistribution.SD_TSaleQuotation_Search(0,
                        0, 0, 0, txtQuotationNo.Text,
                        objLogin_Information.NullDate,
                        Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                        true, objLogin_Information.NullDate,
                        "",
                        objLogin_Information.NullDate,
                        0, 0, 0, 0, 0, 0, 0, 0, "", 0, "",
                        0, 0, 0, 0, "", "", "", "", "", "", 0, 0, 0, out Sql_MyDataSet_Amendment, out SQL_MyDataAdapter_Amendmentno);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet_Amendment != null) && (Sql_MyDataSet_Amendment.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count != 0) && (Sql_MyDataSet_Amendment.IsInitialized != false))
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet_Amendment, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet_Amendment.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
                        btnSave_Top.Enabled = false;
                        btnSaveAndAuthorize_Top.Enabled = false;
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    Sql_MyDataSet_Amendment = null;
                }
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["SaleQuotation_Invoice_TCD_DataSet"] == null || (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                    btnCalculateTCD_Click(sender, e);
                }
                else
                {
                    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                    txtTCDAmount.Text = "";
                    txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                    txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                    Session["SaleQuotation_Invoice_TCD_DataSet"] = null;
                }

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    int varSalesQuotationID = 0;
                    string varSaleQuotationCode = "";
                    int varError_Number = 0;

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varSaleQuotationCode, out varSalesQuotationID);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                if (hdfCustomerInquiryValidTill.Value != "")
                                {
                                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfCustomerInquiryValidTill.Value)) < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())).Date)
                                    {
                                        BL_Common.Error_Message.ShowConfirm((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                        ViewState["ConfirmationPostBack_ValidTill_Save"] = true;
                                        return;
                                    }
                                }

                                Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(false);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                            {
                                ShortClose_Record();
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["SaleQuotation_Invoice_TCD_DataSet"] == null || (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }

                    btnCalculateTCD_Click(sender, e);
                }
                else
                {
                    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                    txtTCDAmount.Text = "";
                    txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                    txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                    Session["SaleQuotation_Invoice_TCD_DataSet"] = null;
                }

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varSaleQuotationID = 0;
                    string varSaleQuotationCode = "";

                    if (hdfCustomerInquiryValidTill.Value != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, hdfCustomerInquiryValidTill.Value)) < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString())).Date)
                        {
                            BL_Common.Error_Message.ShowConfirm((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                            ViewState["ConfirmationPostBack_ValidTill_SaveAndAuthorize"] = true;
                            return;
                        }
                    }

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varSaleQuotationCode, out varSaleQuotationID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varSaleQuotationCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_TSaleQuotation_Search(objLogin_Information.LoginOrganizationUnitID, 0,
                           0, 0, txtQuotationNo.Text,
                           objLogin_Information.NullDate,
                           0,
                           false, objLogin_Information.NullDate,
                           "",
                           objLogin_Information.NullDate,
                           0, 0, 0, 0, 0, 0, 0, 0, "", 0, "",
                           0, 0, 0, 0, "", "", "", "", "", "", 0, 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);


                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_SalesDistribution.SD_TSaleQuotation_Search(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            0,
                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtQuotationNo.Text,
                            Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))),
                            Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                            false,
                            Convert.ToDateTime(dtpEffectiveTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEffectiveTill.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                            Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                            Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                            Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                            Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            txtCustomerName.Text,
                            Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            txtContactPerson.Text,
                            Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value),
                            txtRemarks.Text, txtSubject.Text.Trim(), txtDelivery.Text.Trim(), txtPayment.Text.Trim(), txtPrice.Text.Trim(), txtValidity.Text.Trim(),
                            Convert.ToInt32(hdfDirectorOfSalesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDirectorOfSalesID.Value),
                            Convert.ToInt32(hdfSalesMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesMgrID.Value),
                            Convert.ToInt32(hdfOfficeMgrID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOfficeMgrID.Value),
                            out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["SD_TSaleQuotation_DataSet"] = Sql_MyDataSet;
                    Session["SD_TSaleQuotation_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Amendment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_SalesDistribution = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1))
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TSalesQuotation_Format1.rpt"));
            }
            else
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TSalesQuotation.rpt"));
            }
            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TSalesQuotation.rpt"));
            if (objWS_Report.Sales_Quotation(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SaleQuotationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), ((Session["SaleQuotation_Invoice_TCD_DataSet"]) as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }





        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TSaleQuotation_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TSaleQuotation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Amendment_Combo(Convert.ToByte((Session["SD_TSaleQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                        Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }

            //$$$ If Screen in insert mode

        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);


                Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Amendment_Combo(Convert.ToByte((Session["SD_TSaleQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
            finally
            {

            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Amendment_Combo(Convert.ToByte((Session["SD_TSaleQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
            finally
            {

            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["SD_TSaleQuotation_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SaleQuotation].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Amendment_Combo(Convert.ToByte((Session["SD_TSaleQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_SaleQuotation].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((Session["SD_TSaleQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;

            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;

        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0 && Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }
                ViewState["ProperReference_GetDetail"] = false;
                DataRow My_DataRow;
                DataSet My_DataSet = new DataSet();
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtRefDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferanceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
                hdfCustomerInquiryValidTill.Value = My_DataRow["CustomerInquiryValidTill"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                {
                    txtRefDocDate.Text = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["TransactionDate"].ToString())).ToShortDateString();
                }
                else
                {
                    txtRefDocDate.Text = "";
                }

                ViewState["RefDocNo"] = txtRefDocNo.Text;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;

                if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtRefDocNo.Text = "";
                ViewState["RefDocNo"] = txtRefDocNo.Text;
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else // when so not provided -------------
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
            }
        }

        protected void Set_Customer_And_Branch_Readonly()
        {
            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerName.Enabled = false;
                txtCustomerName.ReadOnly = true;
            }
            else
            {
                cmbCustomerType.Enabled = true;
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    txtCustomerCode.ReadOnly = false;
                    imgbtnCustomer.Enabled = true;
                    imgbtnCustomerName.Enabled = false;
                    txtCustomerName.ReadOnly = true;
                }
                else
                {
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerName.Enabled = true;
                    txtCustomerName.ReadOnly = false;
                }
            }
        }
        protected void txtPayTerm_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayTerm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTerm.ID, out My_DataRow, 0, 0, txtPayTerm.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_Common_Status.Activate, false, true, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTerm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTerm.ID, out My_DataRow);
            hdfPaytermID.Value = My_DataRow["ID"].ToString();
            txtPayTerm.Text = My_DataRow["Code"].ToString();
            txtPayTermDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD.ID, out My_DataRow);

            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCD.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (txtGroupTCD.Text == "")
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
            else
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTerm);

        }

        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (dtpQuotationDate.SelectedDate != null)
            {
                if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
                {
                    DataRow My_DataRow;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceList.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceList.ID, out My_DataRow, 0, 0, txtPriceList.Text.Trim(), Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))), 0, 0, Convert.ToByte(cmbCurrency.SelectedValue), BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                 (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtPriceList.Text.ToString(), false,
                 Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceList.ID, out My_DataRow,
                 BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPriceList.Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

                    hdfPriceListID.Value = My_DataRow["ID"].ToString();
                    txtPriceList.Text = My_DataRow["Code"].ToString();
                    txtPriceListDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["ImageButtonClicked"] = false;

                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
            }
        }

        protected void txtSaleOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();

                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSalesMan_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesMan.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesMan.ID, out My_DataRow,
            //    objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, txtSalesMan.Text.Trim(), 0, 0, Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))), BL_Common.Common.Enum_SituationID.Four);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesMan.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesMan.ID, out My_DataRow);

            hdfSalesManID.Value = My_DataRow["ID"].ToString();
            txtSalesMan.Text = My_DataRow["Code"].ToString();
            txtSalesManDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtDirectorOfSales_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            //    ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
            //    false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
            //    txtDirectorOfSalesCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDirectorOfSalesCode.ID, out My_DataRow,
            //    objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID,
            //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //    0, 0, txtDirectorOfSalesCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))),
            //    BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDirectorOfSalesCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDirectorOfSalesCode.ID, out My_DataRow);

            hdfDirectorOfSalesID.Value = My_DataRow["ID"].ToString();
            txtDirectorOfSalesCode.Text = My_DataRow["Code"].ToString();
            txtDirectorOfSales.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtSalesMgr_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            //    ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
            //    false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
            //    txtSalesMgrCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesMgrCode.ID, out My_DataRow,
            //    objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID,
            //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //    0, 0, txtSalesMgrCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))),
            //    BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesMgrCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesMgrCode.ID, out My_DataRow);

            hdfSalesMgrID.Value = My_DataRow["ID"].ToString();
            txtSalesMgrCode.Text = My_DataRow["Code"].ToString();
            txtSalesMgr.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtOfficeMgr_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            //    ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
            //    false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
            //    txtOfficeMgrCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOfficeMgrCode.ID, out My_DataRow,
            //    objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID,
            //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            //    0, 0, txtOfficeMgrCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))),
            //    BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtOfficeMgrCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOfficeMgrCode.ID, out My_DataRow);

            hdfOfficeMgrID.Value = My_DataRow["ID"].ToString();
            txtOfficeMgrCode.Text = My_DataRow["Code"].ToString();
            txtOfficeMgr.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtCustomerBranchCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.None);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["Description"].ToString();

                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                    if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                        txtPayTerm.Text = My_DataRow["ParentPayTermCode"].ToString();
                        txtPayTermDescription.Text = My_DataRow["ParentPayTerm"].ToString();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTerm.ID, (sender as Control).ID, true);
                    }

                    if (Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString()) == 0)
                    {
                        cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                        currencyChange();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbCurrency.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["ContactPerson"].ToString() != "")
                    {
                        txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                        txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                        txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                        txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                        txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                        {
                            txtPriceList.ReadOnly = true;
                            imgbtnPriceList.Enabled = false;
                            txtPriceList.TabIndex = -1;
                        }
                        else
                        {
                            txtPriceList.ReadOnly = false;
                            imgbtnPriceList.Enabled = true;
                            txtPriceList.TabIndex = 32;
                        }
                    }
                    else
                    {
                        txtPriceList.ReadOnly = false;
                        imgbtnPriceList.Enabled = true;
                        txtPriceList.TabIndex = 32;
                    }

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                }
                else
                {
                    txtPriceList.ReadOnly = false;
                    imgbtnPriceList.Enabled = true;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                }
                Set_Focus_To_Next_Control(sender as Control);
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((sender as Control).ID != btnrdwinClose.ID && (sender as Control).ID != imgbtnCustomer.ID) && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Customer"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    DataRow My_DataRow;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                    ViewState["ImageButtonClicked"] = false;

                    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();
                    hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                    txtPayTerm.Text = My_DataRow["PayTermCode"].ToString();
                    txtPayTermDescription.Text = My_DataRow["PayTerm"].ToString();
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                    hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                    txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                    txtPriceListDescription.Text = My_DataRow["ParentPriceListDescription"].ToString();

                    //hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    //txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    //txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                    //ViewState["CustomerCode"] = txtCustomerCode.Text;

                    if (Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString()) == 0)
                    {
                        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    }
                    else
                    {
                        cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                        if (cmbCurrency.SelectedValue != null)
                        {
                            cmbCurrency.Enabled = false;
                        }
                        else
                        {
                            cmbCurrency.Enabled = true;
                        }
                    }
                    currencyChange();

                    if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                    {
                        txtPriceList.ReadOnly = true;
                        imgbtnPriceList.Enabled = false;
                        txtPriceList.TabIndex = -1;
                    }
                    else
                    {
                        txtPriceList.ReadOnly = false;
                        imgbtnPriceList.Enabled = true;
                        txtPriceList.TabIndex = 32;
                    }

                    //hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                    //txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    //txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();

                    //if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))), BL_Common.Common.Enum_SituationID.Two);

                    //    if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                    //        txtPayTerm.Text = My_DataRow["ParentPayTermCode"].ToString();
                    //        txtPayTermDescription.Text = My_DataRow["ParentPayTerm"].ToString();
                    //        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTerm.ID, (sender as Control).ID, true);
                    //    }

                    //    if (My_DataRow["ContactPerson"].ToString() != "")
                    //    {
                    //        txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                    //        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);
                    //    }

                    //    if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    //        txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                    //        txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                    //        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                    //    }

                    //    if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                    //        txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                    //        txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                    //       
                    //    }
                    //    else
                    //    {
                    //        txtPriceList.ReadOnly = false;
                    //        imgbtnPriceList.Enabled = true;
                    //        txtPriceList.TabIndex = 32;
                    //    }

                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                    //}
                    //else
                    //{
                    //    txtPriceList.ReadOnly = false;
                    //    imgbtnPriceList.Enabled = true;

                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                    //}

                    ViewState["ImageButtonClicked"] = false;
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void txtCustomername_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

            txtCustomerName.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtCustomerName);
            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtReasonTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonTypeCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sales_Quotation_Short_Close_Reason, txtReasonTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonTypeCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Sales_Quotation_Short_Close_Reason, 0, 0, 0, txtReasonTypeCode.Text.Trim(), txtReasonTypeCode.Text.Trim(), false, true);

            hdfReasonTypeID.Value = My_DataRow["ID"].ToString();
            txtReasonTypeCode.Text = My_DataRow["Code"].ToString();
            txtReasonType.Text = My_DataRow["Description"].ToString();

            Set_Focus_To_Next_Control(sender as Control);
            ViewState["ImageButtonClicked"] = false;

        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
        }

        private void SetCustomerControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranchDescription.Text = "";

                //txtCustomerCode.ReadOnly = true;
                txtCustomerCode.Enabled = false;
                //txtCustomerBranchCode.ReadOnly = true;
                txtCustomerBranchCode.Enabled = false;

                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;

                chkSameAsBillingAdd.Enabled = true;

                imgbtnCustomerName.Enabled = true;
                //txtCustomerName.ReadOnly = false;
                txtCustomerName.Enabled = true;

                lblCustomerName.Font.Bold = true;

                rqfvCustomerCode.Enabled = false;
                rqfvCustomerName.Enabled = true;

                cmbDeliveryAdd.Enabled = true;
                cmbBillingAddress.Enabled = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBillingAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                if (cmbBillingAddress.SelectedValue != "" && cmbBillingAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    chkSameAsBillingAdd.Enabled = true;
                    btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SaleQuotationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleQuotationID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnBillingAddressDetail.Enabled = true;
                }
                else
                {
                    chkSameAsBillingAdd.Enabled = false;
                    btnBillingAddressDetail.Enabled = false;
                    btnBillingAddressDetail.Attributes.Remove("onclick");
                }

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryAdd, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                if (cmbDeliveryAdd.SelectedValue != "" && cmbDeliveryAdd.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["SaleQuotationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleQuotationID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnDeliveryAddressDetail.Enabled = true;
                }
                else
                {
                    btnDeliveryAddressDetail.Enabled = false;
                    btnDeliveryAddressDetail.Attributes.Remove("onclick");
                }
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;

                //txtCustomerCode.ReadOnly = false;
                txtCustomerCode.Enabled = true;
                imgbtnCustomer.Enabled = true;

                txtCustomerName.Text = "";
                imgbtnCustomerName.Enabled = false;

                //txtCustomerBranchCode.ReadOnly = false;
                txtCustomerBranchCode.Enabled = true;
                imgbtnCustomerBranch.Enabled = true;

                //txtCustomerName.ReadOnly = true;
                txtCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;

                rqfvCustomerCode.Enabled = true;
                rqfvCustomerName.Enabled = false;
                cmbDeliveryAdd.Enabled = false;
                cmbBillingAddress.Enabled = false;
                cmbDeliveryAdd.Items.Clear();
                cmbBillingAddress.Items.Clear();
                btnBillingAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                chkSameAsBillingAdd.Enabled = false;
            }
            else
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranchDescription.Text = "";
                //txtCustomerCode.ReadOnly = true;
                txtCustomerCode.Enabled = false;
                imgbtnCustomer.Enabled = false;
                //txtCustomerBranchCode.ReadOnly = true;
                txtCustomerBranchCode.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                lblCustomerCode.Font.Bold = false;

                txtCustomerName.Text = "";
                imgbtnCustomerName.Enabled = false;
                //txtCustomerName.ReadOnly = true;
                txtCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomerName.Enabled = false;
                cmbBillingAddress.Items.Clear();
                cmbDeliveryAdd.Items.Clear();
                cmbDeliveryAdd.Enabled = false;
                cmbBillingAddress.Enabled = false;
                btnBillingAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                chkSameAsBillingAdd.Enabled = false;
            }
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }
            else
            {
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                SetCustomerControl();
            }
            Set_Focus_To_Next_Control(cmbCustomerType);
        }

        protected void cmbRefDocType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }

            SetReferenceDocument();
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else
            {
                Set_Focus_To_Next_Control(txtRefDocNo);
            }
        }


        protected void SetReferenceDocument()
        {
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (txtRefDocNo.Text == "")
                {
                    txtRefDocDate.Text = "";
                    txtRefDocNo.Text = "";
                    hdfRefDocID.Value = "";
                    hdfRefDocReferanceID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNo.ID, cmbRefDocType.ID, true);
                }

                lblRefDocNo.Font.Bold = false;
                rqfvRefDocNumber.Enabled = false;
                rqfvRefDocNumber_GetDetail.Enabled = false;
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
            }
            else
            {
                lblRefDocNo.Font.Bold = true;
                rqfvRefDocNumber.Enabled = true;
                rqfvRefDocNumber_GetDetail.Enabled = true;
                txtRefDocNo.ReadOnly = false;
                imgbtnRefDocNo.Enabled = true;
            }

        }
        #region Item Grid Code

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    for (int j = 0; j < (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls.Count); j++)
                    {
                        if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] is TextBox))
                        {
                            if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_QuotationUnits,
                    pconst_grdItemInformation_Rate,
                    pconst_grdItemInformation_Amount,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
            }
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_TSalesQuotationdetail_Dataset"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                // set pricelist as default price list---------
                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                    }

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Enabled = true;
                    }
                    else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                    {
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Enabled = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Checked = false;
                    }
                    else
                    {
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Checked = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Enabled = false;
                    }
                    if (!(item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Checked)
                    {
                        (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                        (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                        (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;

                        (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = hdfCustomerBranchID.Value;
                        (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = txtCustomerBranchCode.Text;
                        (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = txtCustomerBranchDescription.Text;
                    }
                }
                else
                {
                    Set_Item_Nature_Properties(item);
                }

                (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).TabIndex = -1;

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    if (!(item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox).Checked)
                    {
                        if ((item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text == "" || (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = hdfCustomerBranchID.Value;
                            (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = txtCustomerBranchCode.Text;
                            (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = txtCustomerBranchDescription.Text;
                        }

                        DataRow My_DataRow;
                        if (Convert.ToInt32((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32((item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) == 0)
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, false, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                            }
                            else
                            {
                                if (txtPriceList.ReadOnly == false)
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, false, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                    if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                    {
                                        (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                        (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                        (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                    }
                                    else
                                    {
                                        (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                        (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                        (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                    }
                                }
                                else
                                {
                                    (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                    (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                }
                            }

                            if (Convert.ToDecimal((item[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text) != 0)
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), true, false, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToInt32((item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal((item[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
                                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text) * Convert.ToDecimal((item[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text)).ToString();
                                if ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" || (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                }
                            }
                        }
                    }
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                    }
                }


                if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "";
                    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = false;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = false;
                    }
                }

                //if ((item[pconst_grdItemInformation_NA].Controls[0] as CheckBox).Checked)
                //{
                //    (item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Enabled= false;
                //    (item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Text= null;

                //    (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";

                //    (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                //    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                //    (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                //    (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text= "";
                //    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                //    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = "";

                //    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;

                //    (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                //    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                //    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                //    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;

                //    (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox).Text = "";
                //    (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox).Text = "";

                //    (item[pconst_grdItemInformation_AdditionalDescription].Controls[0] as TextBox).Text = "";
                //    (item[pconst_grdItemInformation_AdditionalDescription1].Controls[0] as TextBox).Text = "";

                //    (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_AdditionalDescription].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_AdditionalDescription1].Controls[0] as TextBox).ReadOnly = true;

                //    (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    (item[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    (item[pconst_grdItemInformation_QuotationUnits].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //    (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_QuotationUnits].Controls[0] as RadNumericTextBox).ReadOnly = true;

                //}

                ViewState["Sales_Quotation_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_RequiredDate_TextBoxID, pconst_grdItemInformation_RequiredDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_QuotationUnits,
                    pconst_grdItemInformation_Rate,
                    pconst_grdItemInformation_Amount,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    //(item[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker).Enabled = false;
                }

                // for grid shortcuts...............
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                setControlForNA((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_NA].UniqueName].Controls[0] as CheckBox));

            }

            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

            //    //hdfFixedColumnText1.Value = pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void Set_Item_Nature_Properties(GridEditableItem item)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);
                }

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdItemInformation_NA].Controls[0] as CheckBox).Enabled = true;

                (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_Item].Controls[0] as TextBox));
            }
            else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdItemInformation_NA].Controls[0] as CheckBox).Checked = false;
                (item[pconst_grdItemInformation_NA].Controls[0] as CheckBox).Enabled = false;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";

                (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_NA].Controls[0] as CheckBox).Enabled = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
            }
            setControlForNA((item[pconst_grdItemInformation_NA].Controls[0] as CheckBox));
        }
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranchCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceListCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranchCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceListCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceList.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_NA].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_NA].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkNA_Checked);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                //((e.Item as GridEditableItem)[pconst_grdItemInformation_QuotationUnits].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_QuotationUnits].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(Units_Changed);

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).TextChanged += new EventHandler(Units_Changed);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemType_SelectedIndexChanged);

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as RadNumericTextBox), null, null, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
            }
        }

        protected void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            Set_Item_Nature_Properties(varGridEditableItem);
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
            }
            else
            {
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
            }
        }


        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            double varItemWiseTotalTCDAmount = 0;
            double varItemwiseTotalDiscountAmount = 0;

            if ((Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemDiscountAmount]);
                    }

                }
            }

            if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                ViewState["GrossAmount"] = varTotalNetAmount.ToString();
                //txtGrossAmount.Text = varTotalNetAmount.ToString();
            }

            if (e.Column.UniqueName == pconst_grdItemInformation_ItemTCDAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemWiseTotalTCDAmount.ToString());
                ViewState["TotalItemTCDAmount"] = varItemWiseTotalTCDAmount.ToString();
                //txtTotalItemTCDAmount.Text = varItemWiseTotalTCDAmount.ToString();
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_ItemDiscountAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemwiseTotalDiscountAmount.ToString());
                ViewState["TotalItemDiscountAmount"] = varItemWiseTotalTCDAmount.ToString();
                //txtTotalItemDiscountAmount.Text = varItemwiseTotalDiscountAmount.ToString();
            }
        }
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) != 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    e.Canceled = true;
                    return;
                }

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    e.Canceled = true;
                    return;
                }

                if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                    e.Canceled = true;
                    return;
                }

                if (Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                    e.Canceled = true;
                    return;
                }

                if (Convert.ToByte(cmbCustomerType.SelectedValue) != 0)
                {
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
                    {
                        if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == 0)
                        {
                            ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            e.Canceled = true;
                            return;
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                    e.Canceled = true;
                    return;
                }

                if (Convert.ToByte(cmbCurrency.SelectedValue) == 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    e.Canceled = true;
                    return;
                }
            }


            if (
                   (e.CommandName == RadGrid.PerformInsertCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                  )
            {
                Update_Single_Row_In_Dataset(e);

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["Sales_Quotation_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["Sales_Quotation_Detail_SerialNo"] = 0;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TSalesQuotationdetail_Dataset"] = null;
                Session["SD_TSalesQuotationdetail_Dataset"] = (Session["SD_TSalesQuotationdetail_Dataset_Original"] as DataSet).Copy();
                ViewState["Sales_Quotation_Detail_SerialNo"] = 0;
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    ViewState["Sales_Quotation_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Item, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_QuotationUnits)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_QuotationUnits, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Rate, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_PriceListID)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_PriceListCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_PriceList, false);
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesQuotationdetail_Dataset"];
                    Session["SD_TSalesQuotationdetail_Dataset_Compare"] = (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                            if (txtSaleOrganizationCode.Text != "")
                            {
                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                    DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                    DataSet_Row[pconst_grdItemInformation_SaleQuotationDetailID] = 0;
                                    DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                    ViewState["Sales_Quotation_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                    Session["SD_TSalesQuotationdetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                }
                                else
                                {
                                    if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                    {
                                        DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                        ViewState["Detail_Info_Changed"] = true;
                                    }
                                    else
                                    {
                                        DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                        ViewState["Detail_Info_Changed"] = false;
                                        Session["SD_TSalesQuotationdetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                    }

                                }

                                if ((cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && txtRefDocNo.Text == "")
                                {
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);

                            }

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesQuotationdetail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    Session["SD_TSalesQuotationdetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion End Item Grid

        #region Item Grig Text Change

        protected void txtCustomerBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, (sender as TextBox).Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", (sender as TextBox).Text.Trim(), 0, false, 0, true);

            (varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((cmbCustomerType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular).ToString() && hdfCustomerID.Value != "") || cmbCustomerType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time).ToString()) && dtpQuotationDate.SelectedDate != null)
            {
                // *********  price lists are coming based on customer , transaction date and quantity....................

                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                DataRow My_DataRow;
                int varItemID;
                if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);
                }
                else
                {
                    varItemID = 0;
                }

                int varUOMID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);
                decimal varQuantity = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text));

                if (varItemID != 0)
                {
                    if (varUOMID != 0)
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))), varItemID, varUOMID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, varQuantity, false, false, BL_Common.Common.Enum_SituationID.None);
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, (sender as TextBox).Text.ToString(), false,
                     Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (sender as TextBox).Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

                        (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text))).ToString();

                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            (varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).AutoPostBack = true;
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).AutoPostBack = false;
                        }

                        if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                            }
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == 0)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (dtpQuotationDate.SelectedDate == null)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpQuotationDate);
                }
            }
            //hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void Units_Changed(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text)), false, false, BL_Common.Common.Enum_SituationID.None);
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_QuotationUnits].Controls[0] as TextBox).Text))).ToString();

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));

                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                        }
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                if (Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value) != 0)
                {
                    if (dtpQuotationDate.SelectedDate != null)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Three);

                        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                        (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SalesUOMID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) == 0)
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                            }
                            else
                            {
                                if (txtPriceList.ReadOnly == false)
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                    if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                    {
                                        (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                    }
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                }
                            }
                        }

                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).AutoPostBack = true;
                        }
                        else
                        {
                            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).AutoPostBack = false;
                        }

                        if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox));
                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                        }

                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            if (Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text) != 0)
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
                                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text))).ToString();
                                if ((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" || (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                }
                            }
                        }
                    }
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }


        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            int varItemID;
            if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);
            }
            else
            {
                varItemID = 0;
            }

            if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && varItemID == 0)
            {
                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, varItemID, false, true, BL_Common.Common.Enum_SituationID.Two);
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false : My_DataRow["DecimalAllowed"]);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                    }
                }

                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).AutoPostBack = true;
                }
                else
                {
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).AutoPostBack = false;
                }

                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    if (Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text) != 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution,
                               (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))),
                                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);

                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text))).ToString();
                        if ((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" || (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                        }
                    }
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }
        #endregion Item Grid Text Change

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdItemInformation.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtPriceListCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtPriceListCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];

                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                    }


                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), e);
                        }
                    }
                }
                if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbRefDocType.SelectedValue) != 0)
            {
                if (hdfRefDocID.Value != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtRefDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value), Convert.ToInt32(hdfRefDocID.Value), 0, txtRefDocNo.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    ViewState["ProperReference_GetDetail"] = true;
                    cmbCustomerType.SelectedValue = My_DataRow["CustomerTypeID"].ToString();
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    txtCustomerDescription.Text = My_DataRow["Customer"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranchDescription.Text = My_DataRow["CustomerBranch"].ToString();

                    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                    txtCustomerName.Text = My_DataRow["CustomerName"].ToString();

                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();

                    if (My_DataRow["CurrencyID"].ToString() == "" || My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                        cmbCurrency.Enabled = true;
                    }
                    else
                    {
                        cmbCurrency.Enabled = false;
                    }
                    currencyChange();
                    SetCustomerControl();
                    Set_Customer_And_Branch_Readonly();

                    if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                        hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                        txtPayTerm.Text = My_DataRow["ParentPayTermCode"].ToString();
                        txtPayTermDescription.Text = My_DataRow["ParentPayTerm"].ToString();

                        hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                        txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                        txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                        hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                        txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                        txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                        {
                            txtPriceList.ReadOnly = true;
                            imgbtnPriceList.Enabled = false;
                        }
                        else
                        {
                            txtPriceList.ReadOnly = false;
                            imgbtnPriceList.Enabled = true;
                        }
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTerm.ID, btnGetDetail.ID, true);
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, btnGetDetail.ID, true);
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, btnGetDetail.ID, true);
                    }
                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
                else
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation), (ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }


                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtQuotationNo.Text = ViewState["SaleQuotationNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SaleQuotationNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SaleQuotationNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SaleQuotationNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SaleQuotationNo"];
                                }
                            }
                            ViewState["SaleQuotationNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                SetCustomerControl();
                                for (int i = 0; i < (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows.Count; i++)
                                {
                                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i]["CustomerBranchCode"] = txtCustomerBranchCode.Text;
                                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i]["CustomerBranch"] = txtCustomerBranchDescription.Text;
                                }
                                grdItemInformation.Rebind();
                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbCustomerType);
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCustomerCode_TextChanged(sender, e);
                                for (int i = 0; i < (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows.Count; i++)
                                {
                                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i]["CustomerBranchCode"] = txtCustomerBranchCode.Text;
                                    (Session["SD_TSalesQuotationdetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i]["CustomerBranch"] = txtCustomerBranchDescription.Text;
                                }
                                grdItemInformation.Rebind();
                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCustomerCode);
                            ViewState["ConfirmationPostBack_Customer"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;

                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    //rqfvRefDocType_GetDetail.Enabled = false;
                                    if (txtRefDocNo.Text != "")
                                    {
                                        txtRefDocDate.Text = "";
                                        txtRefDocNo.Text = "";
                                        hdfRefDocID.Value = "";
                                        hdfRefDocReferanceID.Value = "";
                                        ViewState["RefDocNo"] = txtRefDocNo.Text;
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID, false);
                                    }

                                    lblRefDocNo.Font.Bold = false;
                                    rqfvRefDocNumber.Enabled = false;
                                    rqfvRefDocNumber_GetDetail.Enabled = false;
                                    txtRefDocNo.ReadOnly = true;
                                    imgbtnRefDocNo.Enabled = false;
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                else
                                {
                                    //rqfvRefDocType_GetDetail.Enabled = true;
                                    lblRefDocNo.Font.Bold = true;
                                    rqfvRefDocNumber.Enabled = true;
                                    rqfvRefDocNumber_GetDetail.Enabled = true;
                                    txtRefDocNo.ReadOnly = false;
                                    imgbtnRefDocNo.Enabled = true;
                                }
                                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                }
                                else if (txtRefDocNo.Text == "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                }
                            }
                            else
                            {
                                //rqfvRefDocType_GetDetail.Enabled = true;
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbRefDocType);
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtRefDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                                hdfRefDocReferanceID.Value = My_DataRow["ReferenceID"].ToString();
                                txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
                                if (My_DataRow["TransactionDate"].ToString() != "")
                                {
                                    txtRefDocDate.Text = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["TransactionDate"].ToString())).ToShortDateString();
                                }
                                else
                                {
                                    txtRefDocDate.Text = "";
                                }

                                txtRefDocNo.Text = "";
                                txtRefDocDate.Text = "";
                                hdfRefDocID.Value = "";
                                hdfRefDocReferanceID.Value = "";

                                //cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                //ViewState["CustomerType"] = cmbCustomerType.SelectedValue;

                                //txtGroupTCD.Text = "";
                                //txtGroupTCDDescription.Text = "";
                                //hdfGroupTCDID.Value = "";

                                //txtPayTerm.Text = "";
                                //txtPayTermDescription.Text = "";
                                //hdfPaytermID.Value = "";

                                //txtPriceList.Text = "";
                                //txtPriceListDescription.Text = "";
                                //hdfPriceListID.Value = "";

                                //txtPriceList.ReadOnly = false;
                                //imgbtnPriceList.Enabled = true;

                                //SetCustomerControl();
                                //Set_Grid_Value_From_DataSet(0,0,0,0,0,false);

                                ViewState["RefDocNo"] = txtRefDocNo.Text;
                                ViewState["RecordToBeDeleted"] = true;
                            }
                            else
                            {
                                txtRefDocNo.Text = ViewState["RefDocNo"].ToString();
                            }

                            if (txtRefDocNo.Text == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            }

                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, false, 0);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                                Set_Customer_And_Branch_Readonly();
                                ViewState["RecordToBeDeleted"] = true;
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ValidTill_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                int varError_Number = 0;

                                Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                }
                            }

                            ViewState["ConfirmationPostBack_ValidTill_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ValidTill_SaveAndAuthorize"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSaveAndAuthorize.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                int varError_Number = 0;
                                int varSaleQuotationID = 0;
                                string varSaleQuotationCode = "";

                                switch (Convert.ToByte(cmbStatus.SelectedValue))
                                {
                                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                        if ((bool)ViewState["ScreenInEditMode"] == true)
                                        {
                                            varError_Number = Update_Record(true);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                            }
                                        }
                                        else
                                        {
                                            varError_Number = Insert_Record(false, true, out varSaleQuotationCode, out varSaleQuotationID);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varSaleQuotationCode;
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                            }
                                        }
                                        break;
                                    case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                        if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                        {
                                            Amend_Record(true);
                                        }
                                        else
                                        {
                                            varError_Number = Update_Record(true);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                            }
                                        }
                                        break;
                                }
                            }

                            ViewState["ConfirmationPostBack_ValidTill_SaveAndAuthorize"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent[2].ToString(), "", false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent_Grid[2].ToString(), "", false);
                        }


                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnitDescription);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                {
                                                    DataRow My_DataRow;

                                                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                                                    {

                                                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                        hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                                                        txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                        txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                                                        hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                                                        txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                        txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                                    }
                                                    Set_Numbering_System_Sales_organization();
                                                }
                                                else
                                                {
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    lblQuotationNo.Font.Bold = true;
                                                    lblQuotationNo.Font.Italic = true;
                                                    rqfvQuotationNo.Enabled = true;
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                                                    {
                                                        hdfSaleOrganizationID.Value = "";
                                                        txtSaleOrganizationCode.Text = "";
                                                        txtSaleOrganization.Text = "";
                                                        hdfDistributionChannelID.Value = "";
                                                        txtDistributionChannelCode.Text = "";
                                                        txtDistributionChannel.Text = "";
                                                    }
                                                }

                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation:
                                        {
                                            if (varSearchComponent[2].ToString() == txtQuotationNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfQuotationNo);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtQuotationNo);
                                                varControlArrayList.Add(dtpQuotationDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (txtQuotationNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtQuotationNo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleOrganizationID);
                                                varControlArrayList.Add(txtSaleOrganizationCode);
                                                varControlArrayList.Add(txtSaleOrganization);

                                                varControlArrayList.Add(hdfDistributionChannelID);
                                                varControlArrayList.Add(txtDistributionChannelCode);
                                                varControlArrayList.Add(txtDistributionChannel);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSaleOrganizationCode);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDistributionChannelID);
                                                varControlArrayList.Add(txtDistributionChannelCode);
                                                varControlArrayList.Add(txtDistributionChannel);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferanceID);
                                                varControlArrayList.Add(txtRefDocNo);
                                                varControlArrayList.Add(txtRefDocDate);
                                                varControlArrayList.Add(hdfCustomerInquiryValidTill);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_15, varSearchComponent.Length);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                ViewState["RefDocNo"] = txtRefDocNo.Text;
                                                Set_Focus_To_Next_Control(txtRefDocNo);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReasonTypeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfReasonTypeID);
                                                varControlArrayList.Add(txtReasonTypeCode);
                                                varControlArrayList.Add(txtReasonType);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtReasonTypeCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesMan.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesManID);
                                                varControlArrayList.Add(txtSalesMan);
                                                varControlArrayList.Add(txtSalesManDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesMan);
                                            }

                                            if (varSearchComponent[2].ToString() == txtDirectorOfSalesCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDirectorOfSalesID);
                                                varControlArrayList.Add(txtDirectorOfSalesCode);
                                                varControlArrayList.Add(txtDirectorOfSales);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtDirectorOfSalesCode);
                                            }
                                            if (varSearchComponent[2].ToString() == txtSalesMgrCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesMgrID);
                                                varControlArrayList.Add(txtSalesMgrCode);
                                                varControlArrayList.Add(txtSalesMgr);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesMgrCode);
                                            }
                                            if (varSearchComponent[2].ToString() == txtOfficeMgrCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOfficeMgrID);
                                                varControlArrayList.Add(txtOfficeMgrCode);
                                                varControlArrayList.Add(txtOfficeMgr);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtOfficeMgrCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);

                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranchDescription);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(txtContactPerson);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);

                                                ViewState["CustomerCode"] = txtCustomerCode.Text;
                                                if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
                                                {
                                                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                }
                                                if (cmbCurrency.SelectedValue != null)
                                                {
                                                    cmbCurrency.Enabled = false;
                                                }
                                                else
                                                {
                                                    cmbCurrency.Enabled = true;
                                                }
                                                currencyChange();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerBranchCode.ID, false);

                                                // DataRow My_DataRow;
                                                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                                                {
                                                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(txtQuotationDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtQuotationDate.Text))), BL_Common.Common.Enum_SituationID.Two);

                                                    //if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{
                                                    //    hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                                                    //    txtPayTerm.Text = My_DataRow["ParentPayTermCode"].ToString();
                                                    //    txtPayTermDescription.Text = My_DataRow["ParentPayTerm"].ToString();
                                                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTerm.ID, (sender as Control).ID, true);
                                                    //}

                                                    //if (My_DataRow["ContactPerson"].ToString() != "")
                                                    //{
                                                    //    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);
                                                    //}

                                                    //if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{
                                                    //    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                    //    txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                                                    //    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                                                    //    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                                                    //}

                                                    //if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{
                                                    //    hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                                                    //    txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                                                    //    txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                                                    if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                                                    {
                                                        txtPriceList.ReadOnly = true;
                                                        imgbtnPriceList.Enabled = false;
                                                        txtPriceList.TabIndex = -1;
                                                    }
                                                    else
                                                    {
                                                        txtPriceList.ReadOnly = false;
                                                        imgbtnPriceList.Enabled = true;
                                                        txtPriceList.TabIndex = 32;
                                                    }
                                                    //}
                                                    //else
                                                    //{
                                                    //    txtPriceList.ReadOnly = false;
                                                    //    imgbtnPriceList.Enabled = true;
                                                    //    txtPriceList.TabIndex = 32;
                                                    //}

                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                                                }
                                                else
                                                {
                                                    txtPriceList.ReadOnly = false;
                                                    imgbtnPriceList.Enabled = true;

                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                                                }

                                                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                                                {
                                                    if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                                                    {
                                                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                        ViewState["ConfirmationPostBack_Customer"] = true;
                                                        return;
                                                    }
                                                }

                                                Set_Focus_To_Next_Control(txtCustomerCode);
                                            }

                                            if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomerName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtCustomerName);
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranchDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                DataRow My_DataRow;
                                                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                                                {
                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                                                    if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                                                        txtPayTerm.Text = My_DataRow["ParentPayTermCode"].ToString();
                                                        txtPayTermDescription.Text = My_DataRow["ParentPayTerm"].ToString();
                                                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTerm.ID, (sender as Control).ID, true);
                                                    }

                                                    if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                                                        currencyChange();
                                                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbCurrency.ID, (sender as Control).ID, true);
                                                    }

                                                    if (My_DataRow["ContactPerson"].ToString() != "")
                                                    {
                                                        txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);
                                                    }

                                                    if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                        txtGroupTCD.Text = My_DataRow["GroupTCDCode"].ToString();
                                                        txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                                                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCD.ID, (sender as Control).ID, true);
                                                    }

                                                    if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                                                        txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                                                        txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                                                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                                                        {
                                                            txtPriceList.ReadOnly = true;
                                                            imgbtnPriceList.Enabled = false;
                                                            txtPriceList.TabIndex = -1;
                                                        }
                                                        else
                                                        {
                                                            txtPriceList.ReadOnly = false;
                                                            imgbtnPriceList.Enabled = true;
                                                            txtPriceList.TabIndex = 32;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        txtPriceList.ReadOnly = false;
                                                        imgbtnPriceList.Enabled = true;
                                                        txtPriceList.TabIndex = 32;
                                                    }

                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                                                }
                                                else
                                                {
                                                    txtPriceList.ReadOnly = false;
                                                    imgbtnPriceList.Enabled = true;

                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                                                }
                                                Set_Focus_To_Next_Control(txtCustomerBranchCode);
                                            }

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_CustomerBranchCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPayTerm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPaytermID);
                                                varControlArrayList.Add(txtPayTerm);
                                                varControlArrayList.Add(txtPayTermDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtPayTerm);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGroupTCD.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCD);
                                                varControlArrayList.Add(txtGroupTCDDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) == 0)
                                                {
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                                                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                    txtTCDAmount.Text = "";
                                                    txtTotalItemTCDAmount.Text = "";
                                                    txtAdjustmentAmount.Text = "";
                                                    txtTotalItemDiscountAmount.Text = "";
                                                    txtSuspenseAmount.Text = "";
                                                    txtDiscountAmount.Text = "";
                                                    txtNetAmount.Text = "";
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnCalculateTCD.ID, false);
                                                }
                                            }


                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_GroupTCDCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox));
                                                            }
                                                        }

                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch://SD_MPriceList:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPriceList.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPriceListID);
                                                varControlArrayList.Add(txtPriceList);
                                                varControlArrayList.Add(txtPriceListDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtPriceList);
                                            }


                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_PriceListCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_15, varSearchComponent.Length);
                                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text) * Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text)).ToString();
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {

                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                    DataRow My_DataRow;
                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) == 0)
                                                        {
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                        }
                                                        else
                                                        {
                                                            if (txtPriceList.ReadOnly == false)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                                                if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                                }
                                                                else
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                            }
                                                        }
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                    }

                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }

                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                        {
                                                            if (Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text) != 0)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text) * Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text)).ToString();
                                                                if (((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "")
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                                                }
                                                            }
                                                        }
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["AccountDefinationInformationCommon"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Decimal_Allowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    DataRow My_DataRow;

                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) == 0)
                                                        {
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                        }
                                                        else
                                                        {
                                                            if (txtPriceList.ReadOnly == false)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                                                if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                                }
                                                                else
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                            }
                                                        }
                                                    }

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                        {
                                                            if (Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text) != 0)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text, false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text, Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text) * Convert.ToDecimal(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text)).ToString();
                                                                if (((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text == "")
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                                                }
                                                                hdfSearchComponent.Value = "";
                                                            }
                                                        }
                                                    }
                                                }
                                                Session["AccountDefinationInformationCommon"] = null;
                                            }
                                        }
                                        break;

                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";

                        }
                    }
                    break;
            }
        }


        protected void cmbBillingAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetBillingAddressAttrubute();
        }
        protected void cmbDeliveryAdd_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDeliveryAddAttrubute();
        }

        private void SetBillingAddressAttrubute()
        {
            if (cmbBillingAddress.SelectedValue != "" && cmbBillingAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                chkSameAsBillingAdd.Enabled = true;
                btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SaleQuotationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleQuotationID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnBillingAddressDetail.Enabled = true;
                Set_Focus_To_Next_Control(cmbBillingAddress);
            }
            else
            {
                btnBillingAddressDetail.Enabled = false;
                btnBillingAddressDetail.Attributes.Remove("onclick");
                chkSameAsBillingAdd.Checked = false;
                btnDeliveryAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnBillingAddressDetail);
            }
        }

        private void SetDeliveryAddAttrubute()
        {
            if (cmbDeliveryAdd.SelectedValue != "" && cmbDeliveryAdd.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["SaleQuotationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleQuotationID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnDeliveryAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
            else
            {
                btnDeliveryAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
        }

        protected void chkSameAsBillingAdd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSameAsBillingAdd.Checked == true)
            {
                cmbDeliveryAdd.SelectedValue = cmbBillingAddress.SelectedValue;
                btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["SaleQuotationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleQuotationID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnDeliveryAddressDetail.Enabled = true;
                cmbDeliveryAdd.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
            else
            {
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                btnDeliveryAddressDetail.Enabled = false;
                cmbDeliveryAdd.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
            }
        }

        protected void chkNA_Checked(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            setControlForNA(sender);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_NA].Controls[0] as CheckBox));
        }

        private void setControlForNA(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_NA].Controls[0] as CheckBox).Checked == true)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName = pconst_grdItemInformation_QuotationUnits.Remove(pconst_grdItemInformation_QuotationUnits.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName = pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1);

                //(varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker).ReadOnly = true;
                //(varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                (varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;

                //(varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                //(varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;

                (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription1].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription1].Controls[0] as TextBox).ReadOnly = true;

                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).ReadOnly = true;


            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName = pconst_grdItemInformation_QuotationUnits;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName = pconst_grdItemInformation_Rate;

                //(varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker).Enabled = true;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = false;
                }

                //(varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
                //(varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = false;
                }

                //(varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = false;
                //(varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = false;

                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = false;
                //(varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = false;

                (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_AdditionalDescription1].Controls[0] as TextBox).ReadOnly = false;

                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Rate].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Quantity].UniqueName].Controls[0] as TextBox).ReadOnly = false;

            }

        }

        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(1, 1, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["SaleQuotation_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SaleQuotation_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(1, 1, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpQuotationDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpQuotationDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    Session["SaleQuotation_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SaleQuotation_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                    grdInvoiceTCD.DataSource = (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    grdInvoiceTCD.Items[i].Edit = true;
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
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
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        //Change
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToByte(row["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToBoolean(row["HasEffectOnNetRate"]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }

                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varSuspenseAmount.ToString());
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)), (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                }

            }

        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), out My_DataRow);
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                    }
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForSupplierIsMandatory()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }



        //change
        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
            txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
            txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();

            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Gross amount is mandatory for calculating TCD");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                return;
            }
            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
            {
                if (Session["SaleQuotation_Invoice_TCD_DataSet"] == null || (Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SaleQuotation_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SaleQuotation_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                    CalculateTCDAmount((Session["SD_TSalesQuotationdetail_Dataset"] as DataSet), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
                }
            }
        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i][pconst_grdItemInformation_Amount]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tsalequotationdetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                }
            }

            Session["SD_TSalesQuotationdetail_Dataset"] = SQL_MyDataSet_Detail_Information;
        }


        # endregion


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }
        //>>

        //protected void calQuotationDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceQuotationDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calQuotationDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtQuotationDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calEffectiveTill_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEffectiveTill.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEffectiveTill.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEffectiveTill);
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Calendar_Property(sender as TextBox, varSelectedDate);
        //            Set_Focus_To_Next_Control(sender as TextBox);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtQuotationDate.ID)
        //    {
        //        calQuotationDate.VisibleDate = varDate;
        //        calQuotationDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEffectiveTill.ID)
        //    {
        //        calEffectiveTill.VisibleDate = varDate;
        //        calEffectiveTill.SelectedDate = varDate;
        //    }
        //}

    }
}

