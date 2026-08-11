using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI.Grid;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TSupplierOrderInvoice : System.Web.UI.Page
    {
        #region Variable Declaration
        const byte pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice = 0;
        const byte pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Admin objWS_Admin;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdSupplierOrderInvoice_Edit = "Edit";
        const string pconst_grdSupplierOrderInvoice_Delete = "Delete";
        const string pconst_grdSupplierOrderInvoice_SupplierOrderInvoiceDetailID = "SupplierOrderInvoiceDetailID";
        const string pconst_grdSupplierOrderInvoice_ReferenceID = "ReferenceID";
        const string pconst_grdSupplierOrderInvoice_SupplierOrderInvoiceID = "SupplierOrderInvoiceID";
        const string pconst_grdSupplierOrderInvoice_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdSupplierOrderInvoice_RefDocID = "RefDocID";
        const string pconst_grdSupplierOrderInvoice_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdSupplierOrderInvoice_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdSupplierOrderInvoice_RefDocNo = "RefDocNo";
        const string pconst_grdSupplierOrderInvoice_RefDocDate = "RefDocDate";
        const string pconst_grdSupplierOrderInvoice_DRGRNo = "DRGRNo";
        const string pconst_grdSupplierOrderInvoice_DRGRDate = "DRGRDate";
        const string pconst_grdSupplierOrderInvoice_ItemNatureID = "ItemNatureID";
        const string pconst_grdSupplierOrderInvoice_ItemNature = "ItemNature";
        const string pconst_grdSupplierOrderInvoice_ItemID = "ItemID";
        const string pconst_grdSupplierOrderInvoice_ItemCode = "ItemCode";
        const string pconst_grdSupplierOrderInvoice_Item = "Item";
        const string pconst_grdSupplierOrderInvoice_Item1 = "Item1";
        const string pconst_grdSupplierOrderInvoice_UOMID = "UOMID";
        const string pconst_grdSupplierOrderInvoice_UOMCode = "UOMCode";
        const string pconst_grdSupplierOrderInvoice_UOM = "UOM";
        const string pconst_grdSupplierOrderInvoice_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdSupplierOrderInvoice_Units = "Units";
        const string pconst_grdSupplierOrderInvoice_Rate = "Rate#";
        const string pconst_grdSupplierOrderInvoice_NetRate = "NetRate";
        const string pconst_grdSupplierOrderInvoice_NetRateExcludingOtherTCD = "NetRateExcludingOtherTCD";
        const string pconst_grdSupplierOrderInvoice_Rate_NotCompulsary = "Rate";
        const string pconst_grdSupplierOrderInvoice_RefDocNetRate = "RefDocNetRate";
        const string pconst_grdSupplierOrderInvoice_RefDocNetRateExcludingOtherTCD = "RefDocNetRateExcludingOtherTCD";
        const string pconst_grdSupplierOrderInvoice_CurrencyID = "CurrencyID";
        const string pconst_grdSupplierOrderInvoice_Currency = "Currency";

        const string pconst_grdSupplierOrderInvoice_Amount = "Amount";
        const string pconst_grdSupplierOrderInvoice_NetRefDocAmount = "NetRefDocAmount";
        const string pconst_grdSupplierOrderInvoice_NetPurchaseAmount = "NetPurchaseAmount";
        const string pconst_grdSupplierOrderInvoice_TCDAmount = "TCDAmount";
        const string pconst_grdSupplierOrderInvoice_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdSupplierOrderInvoice_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdSupplierOrderInvoice_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdSupplierOrderInvoice_NetAmount = "NetAmount";
        const string pconst_grdSupplierOrderInvoice_Cost = "Cost";
        const string pconst_grdSupplierOrderInvoice_Remark = "Remark";
        const string pconst_grdSupplierOrderInvoice_Remark1 = "Remark1";
        const string pconst_grdSupplierOrderInvoice_Createdby = "Createdby";
        const string pconst_grdSupplierOrderInvoice_CreationDate = "CreationDate";
        const string pconst_grdSupplierOrderInvoice_ModifyBy = "ModifyBy";
        const string pconst_grdSupplierOrderInvoice_ModificationDate = "ModificationDate";

        const int pconst_grdSupplierOrderInvoice_ColIndex_Edit = 0;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Delete = 1;
        const int pconst_grdSupplierOrderInvoice_ColIndex_SupplierOrderInvoiceDetailID = 2;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ReferenceID = 3;
        const int pconst_grdSupplierOrderInvoice_ColIndex_SupplierOrderInvoiceID = 4;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocSoftwareSubComponentID = 5;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocID = 6;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocDetailID = 8;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocNo = 9;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocDate = 10;
        const int pconst_grdSupplierOrderInvoice_ColIndex_DRGRNo = 11;
        const int pconst_grdSupplierOrderInvoice_ColIndex_DRGRDate = 12;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ItemNatureID = 13;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ItemNature = 14;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ItemID = 15;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ItemCode = 16;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Item = 17;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Item1 = 18;
        const int pconst_grdSupplierOrderInvoice_ColIndex_UOMID = 19;
        const int pconst_grdSupplierOrderInvoice_ColIndex_UOMCode = 20;
        const int pconst_grdSupplierOrderInvoice_ColIndex_UOM = 21;
        const int pconst_grdSupplierOrderInvoice_ColIndex_DecimalAllowed = 22;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Units = 23;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Rate = 24;
        const int pconst_grdSupplierOrderInvoice_ColIndex_NetRate = 25;
        const int pconst_grdSupplierOrderInvoice_ColIndex_NetRateExcludingOtherTCD = 26;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocNetRate = 27;
        const int pconst_grdSupplierOrderInvoice_ColIndex_RefDocNetRateExcludingOtherTCD = 28;
        const int pconst_grdSupplierOrderInvoice_ColIndex_CurrencyID = 29;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Currency = 30;

        const int pconst_grdSupplierOrderInvoice_ColIndex_Amount = 31;
        const int pconst_grdSupplierOrderInvoice_ColIndex_NetRefDocAmount = 32;
        const int pconst_grdSupplierOrderInvoice_ColIndex_NetPurchaseAmount = 33;
        const int pconst_grdSupplierOrderInvoice_ColIndex_TCDAmount = 34;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ItemTCDAmount = 35;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ItemTCDDiscountAmount = 36;
        const int pconst_grdSupplierOrderInvoice_ColIndex_SuspenseAmount = 37;
        const int pconst_grdSupplierOrderInvoice_ColIndex_NetAmount = 38;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Cost = 39;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Remark = 40;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Remark1 = 41;
        const int pconst_grdSupplierOrderInvoice_ColIndex_Createdby = 42;
        const int pconst_grdSupplierOrderInvoice_ColIndex_CreationDate = 43;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ModifyBy = 44;
        const int pconst_grdSupplierOrderInvoice_ColIndex_ModificationDate = 45;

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
        const string pconst_grdInvoiceTCD_TCDType = "TCDType";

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
        const int pconst_grdInvoiceTCD_ColIndex_TCDLevelID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes              
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvOrganizationCodeDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvInvoiceType.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();
                rqfvInvoiceCategory.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvInvoiceNumber.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvInvoiceDate.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvInvoiceToSupplier.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvSupplierInvoiceNo.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString();
                rqfvInvoiceToSupplierDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvSupplierName.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvSupplierNameDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqvfSupplierCode.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvSupplierCodeDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvPayTerm.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCurrencyDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();
                //rqfvAmount.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvReferencedocumenttypeDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();
                rqfvRefDoc.ErrorMessage = (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] == null ? null : (ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] == null ? null : (ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["UpdateReferenceData"] = false;
                ViewState["SupplierOrderInvoiceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierOrderInvoiceID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                // Added by Sudhir
                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                // End

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtInvoiceNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(dtpInvoiceDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtSupplierInvoiceNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierInvoiceNo"].ToString();
                // GridColumnChange();
                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();

                cmbInvoiceCategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SuppOrderInvoiceCategoryID"].ToString();
                ViewState["Category"] = cmbInvoiceCategory.SelectedValue;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt16(cmbInvoiceCategory.SelectedValue), objLogin_Information.LoginLanguageID, true);
                //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue), objLogin_Information.LoginLanguageID, true);

                hdfPurchaseTypeGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PurchasecategoryID"].ToString();
                txtPurchaseTypeGroupcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PurchasecategoryCode"].ToString();
                txtPurchaseTypeGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Purchasecategory"].ToString();
                cmbInvoiceToSupplier.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                ViewState["SupplierType"] = cmbInvoiceToSupplier.SelectedValue;
                hdfSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                ViewState["SupplierCode"] = txtSupplierCode.Text.Trim();
                txtSupplierDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                txtSupplierName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();
                hdfSupplierBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                txtSupplierBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierBranchCode"].ToString();
                txtSupplierBranchDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierBranch"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                currencyChange();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                txtDRGRExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["DRGRExchangeRate"].ToString());
                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;

                hdfPayterm.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayterm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPaytermDesc.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfDueDays.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["DueDays"].ToString();
                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                hdfRefDocNoID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                cmbReferencedocumenttype.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                txtRefDocNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"].ToString() != "")
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"]).ToShortDateString());
                }
                else
                {
                    txtRefDocDate.Text = "";
                }
                if (txtGroupTCDCode.Text != "")
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                    //btnCalculateTCD.Enabled = true;
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                    //btnCalculateTCD.Enabled = false;
                }

                hdfOtherGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"].ToString();
                txtOtherGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"].ToString();
                txtOtherGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"].ToString();

                ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;
                ViewState["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text;
                ViewState["OtherGroupTCDDescription"] = txtOtherGroupTCDDescription.Text;

                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtGSTAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GSTAmount"].ToString();
                txtSuspenseAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"].ToString();

                hdfOtherGroupTCDAmount.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"].ToString();
                ViewState["ItemLevelTCDAmount"] = hdfOtherGroupTCDAmount.Value;
                ActivateRelatedButtons();
                Set_Blank_Values();
                if (txtOtherGroupTCDCode.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, pnlTCDAmount);

                if ((txtExchangeRate.Text != "") && (txtExchangeRate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType)))
                {
                    txtNetAmountExcludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value)));
                }

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]).ToString() == "")
                {
                    dtpPaymentDueDate.SelectedDate = null;
                    //Set_Calendar_Property(txtPaymentDueDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpPaymentDueDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]);
                    //Set_Calendar_Property(txtPaymentDueDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]));
                    // dtpPaymentDueDate.SelectedDate = Convert.ToDateTime(ViewState["PaymentDueDate"]).AddDays(Convert.ToDouble(hdfDueDays.Value.ToString()));
                }
                //Payment Due Date                             
                hdfBankCreditDetailID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["BankCreditDetailID"].ToString();
                hdfBankCreditDetailID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["BankCreditDetailReferenceID"].ToString();
                txtLetterOfCredit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["BankCreditDetailNumber"].ToString();

                if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
                {
                    hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt));
                }
                else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
                {
                    hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt));
                }
                else
                {
                    hdfDRGRSoftwareSubComponentID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();


                ViewState["Referencedocumenttype"] = cmbReferencedocumenttype.SelectedValue;
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                ViewState["RefDocNo"] = txtRefDocNo.Text.Trim();
                ViewState["Category"] = cmbInvoiceCategory.SelectedValue;

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                //Get_Document_Amount(Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                Get_Document_Amount(0, 0);
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows.Count.ToString());

                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows.Count.ToString());

                statusChanged();
                RefDocTypeChange();

                ChangeInvoiceToSupplier();

                cmbNumberingType.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GenerateSupplierOrderInvoice"]) == true &&
                    cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)))
                {
                    pnlOperationButton.Enabled = false;
                    pnlOperationButton_Top.Enabled = false;
                    //  chkSupplierOrderInvoice.Checked = true;
                    //  msg.Visible = true;
                }
                else
                {
                    pnlOperationButton.Enabled = true;
                    pnlOperationButton_Top.Enabled = true;
                    //  chkSupplierOrderInvoice.Checked = false;
                    //  msg.Visible = false;
                }

                if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GenerateSupplierOrderInvoice"]) == true)
                {
                    chkSupplierOrderInvoice.Checked = true;
                    msg.Visible = true;
                }
                else
                {
                    chkSupplierOrderInvoice.Checked = false;
                    msg.Visible = false;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }

        }

        #endregion

        #region Update_Into_DataSet

        protected bool
            Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["InvoiceTypeUserDefineTypeID"] = Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingType.SelectedValue);
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInvoiceNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierInvoiceNo"] = txtSupplierInvoiceNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = Convert.ToInt32(cmbInvoiceToSupplier.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplierDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierName"] = txtSupplierName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierBranchCode"] = txtSupplierBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SupplierBranch"] = txtSupplierBranchDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayterm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayterm.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayterm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPaytermDesc.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCDCode"] = txtOtherGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherGroupTCD"] = txtOtherGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                if (dtpPaymentDueDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["BankCreditDetailID"] = hdfBankCreditDetailID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["BankCreditDetailReferenceID"] = hdfBankCreditDetailReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailReferenceID.Value; ;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["BankCreditDetailNumber"] = txtLetterOfCredit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, pnlTCDAmount);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["NetAmountExcludingOtherTCD"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["OtherTCDAmount"] = hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocID"] = hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"] = txtRefDocNo.Text.Trim();

                if (txtRefDocDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRefDocDate.Text);
                }
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;

            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord_Top.Text != "")
            {
                txtRecord.Text = txtRecord_Top.Text;
            }
            else
            {
                txtRecord_Top.Text = "";
            }
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord.Text != "")
            {
                txtRecord_Top.Text = txtRecord.Text;
            }
            else
            {
                txtRecord.Text = "";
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

                //*** Screen wise changes
                msg.Visible = false;
                hdfOtherGroupTCDAmount.Value = "";
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["SupplierOrderInvoiceID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Currency"] = 0;
                ViewState["SupplierID"] = "";
                ViewState["SupplierCode"] = "";
                ViewState["SupplierDescription"] = "";
                ViewState["SupplierName"] = "";

                ViewState["SetReadOnlyColumn"] = true;
                ViewState["ConfirmationPostBack_FromCurrency"] = false;
                ViewState["ConfirmationPostBack_SupplierName"] = false;
                ViewState["SupplierType"] = "";
                ViewState["Category"] = "";
                ViewState["ConfirmationPostBack_Category"] = false;
                ViewState["ConfirmationPostBack_SupplierType"] = false;
                ViewState["ConfirmationPostBack"] = false;
                ViewState["UpdateReferenceData"] = false;
                ViewState["ConfirmationPostBack_OtherTCD"] = false;
                ViewState["OtherGroupTCDID"] = 0;
                hdfDRGRSoftwareSubComponentID.Value = "";

                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                rqfvSupplierName.Enabled = false;

                txtSupplierBranchCode.ReadOnly = false;
                imgbtnAddressClass.Enabled = true;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                rqvfSupplierCode.Enabled = true;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;


                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingType.Text = "";
                hdfPurchaseTypeGroupID.Value = "";
                txtPurchaseTypeGroupcode.Text = "";
                txtPurchaseTypeGroup.Text = "";
                cmbInvoiceToSupplier.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtBalanceAmount.Text = "";
                dtpInvoiceDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                txtSupplierInvoiceNumber.Text = "";
                dtpPaymentDueDate.SelectedDate = null;
                txtInvoiceNumber.Text = "";
                txtReferenceEntryNumber.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                txtSupplierName.Text = "";
                hdfSupplierBranchID.Value = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranchDescription.Text = "";
                txtRemark.Text = "";
                txtExchangeRate.Text = "";
                hdfPayterm.Value = "";
                txtPayterm.Text = "";
                txtPaytermDesc.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                hdfOtherGroupTCDID.Value = "";
                txtOtherGroupTCDCode.Text = "";
                txtOtherGroupTCDDescription.Text = "";

                txtReversalRemark.Text = "";

                cmbReferencedocumenttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbInvoiceCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtRefDocNo.Text = "";
                hdfRefDocNoID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocDate.Text = "";


                hdfDRCrNumberFromReferenceID.Value = "";
                hdfDRCrNumberFromID.Value = "";
                txtDRCrNumberFrom.Text = "";

                txtDRCrNumberTo.Text = "";
                hdfDRCrNumberToID.Value = "";
                hdfDRCrNumberToReferenceID.Value = "";

                txtDRGRExchangeRate.Text = "";

                //btnCalculateTCD.Enabled = false;
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";
                txtNetAmountExcludingOH.Text = "";

                //Set_Calendar_Property(txtInvoiceDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtPaymentDueDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                cmbNumberingType.Enabled = true;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls(true);
                }
                //==================================================================================================================================
                //Commented By Vishal Singh
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    //  Set_Default_Value_In_Controls(true);
                    txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                    txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                    hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }
                //==================================================================================================================================
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtNumberingType.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }
                //if (objLogin_Information.RoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                //{
                //    hdfOrganizationUnitID.Value = "";
                //    txtOrganizationUnitCode.Text = "";
                //    txtOrganizationUnit.Text = "";
                //    txtOrganizationUnitCode.ReadOnly = false;
                //    imgbtnOrganizationUnit.Enabled = true;
                //    cmbNumberingType.Enabled = true;
                //    cmbNumberingType.SelectedValue = "";
                //    txtNumberingType.Text = "";
                //}
                //else
                //{
                //    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    txtNumberingType.Text = "";
                //    Set_Default_Value_In_Controls(false);
                //}

                ViewState["ItemLevelTCDAmount"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PM_ACC_TSupplierOrderInvoice_DataAdapter"] = null;
                ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] = null;
                ViewState["PM_ACC_TSupplierOrderInvoice"] = null;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, false);

                pnlReversalInfo.Enabled = true;
                //lblReversalNumber.Font.Bold = false;
                lblReversalDate.Font.Bold = false;
                //rqfvReversalNumber.Enabled = false;
                rqfvReversalDate.Enabled = false;

                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");

                chkSupplierOrderInvoice.Checked = false;


                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtInvoiceNumber, txtInvoiceNumber.ID, imgbtnInvoiceNumber.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName, txtSupplierName.ID, imgbtnSupplierName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierOrderInvoice_Reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtSupplierBranchCode, txtSupplierBranchCode.ID, imgbtnAddressClass.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayterm, txtPayterm.ID, imgbtnPayterm.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode, txtPurchaseTypeGroupcode.ID, imgbtnPurchaseTypeGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtDRCrNumberFrom, txtDRCrNumberFrom.ID, imgbtnDRCrNumberFrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtDRCrNumberTo, txtDRCrNumberTo.ID, imgbtnDRCrNumberTo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode, txtOtherGroupTCDCode.ID, imgbtnOtherGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode, txtOtherGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail, txtLetterOfCredit, txtLetterOfCredit.ID, imgbtnLetterOfCredit.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingType, txtNumberingType.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);

            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            Set_Atribute_For_Search_Component_And_Link_Window_CategoryWise();
        }

        private void Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise()
        {
            if (cmbReferencedocumenttype.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
        }

        private void Set_Atribute_For_Search_Component_And_Link_Window_CategoryWise()
        {
            if (cmbInvoiceCategory.SelectedValue == Convert.ToString((Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtDRCrNumberFrom, txtDRCrNumberFrom.ID, imgbtnDRCrNumberFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtDRCrNumberTo, txtDRCrNumberTo.ID, imgbtnDRCrNumberTo.ID, "", 0, "");
            }
            else if (cmbInvoiceCategory.SelectedValue == Convert.ToString((Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtDRCrNumberFrom, txtDRCrNumberFrom.ID, imgbtnDRCrNumberFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtDRCrNumberTo, txtDRCrNumberTo.ID, imgbtnDRCrNumberTo.ID, "", 0, "");
            }
        }
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier_RevarsalRemark) + "')");
        //            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier_RevarsalRemark) + "')");
        //        }
        //        else
        //        {
        //            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier) + "')");
        //            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier) + "')");
        //        }
        //    }
        //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "',0,0,true,0)");
        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + ",'" + ViewState["SupplierOrderInvoiceID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSupplierOrderInvoiceID, int varReferenceID, bool varFromPageLoad, byte varSituationID, DataSet varDetailDataset)
        {
            try
            {
                if (Search_Detail_Information(varSupplierOrderInvoiceID, varReferenceID, varFromPageLoad, varSituationID, varDetailDataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdSupplierOrderInvoice);

                    grdSupplierOrderInvoice.DataSource = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoiceDetail"];
                    grdSupplierOrderInvoice.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierOrderInvoiceID, int varReferenceID, bool varFromPageLoad, byte varSituationID, DataSet varDetailDataset)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varSupplierOrderInvoiceID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSupplierOrderInvoice);
                    ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["PM_ACC_TSupplierOrderInvoiceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierOrderInvoiceID == 0 && varFromPageLoad == false && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PM_ACC_TSupplierOrderInvoiceDetail_Original"] = (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //if (varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                    //{
                    //    (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Rows.Clear();
                    //    ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = null;
                    //}

                    returnVal = objWS_Account.PM_ACC_TSupplierOrderInvoice_Search_Detail_Information(0,
                        objLogin_Information.LoginReferenceID, varSupplierOrderInvoiceID,
                        Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                        Convert.ToInt32(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(),
                        Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                        Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToInt16(hdfDRGRSoftwareSubComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDRGRSoftwareSubComponentID.Value), txtDRCrNumberFrom.Text.Trim(), txtDRCrNumberTo.Text.Trim(),
                        varSituationID,
                        varDetailDataset,
                            out SQL_MyDataSet_Detail_Information,
                            out SQL_MyDataAdapter);

                    ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;

                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                    //    {
                    //        (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //    }
                    //    else
                    //    {
                    //        ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //    ViewState["PM_ACC_TSupplierOrderInvoiceDetail_Original"] = (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Copy();
                    //}


                    //ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                    //ViewState["PM_ACC_TSupplierOrderInvoiceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    //(ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //ViewState["PM_ACC_TSupplierOrderInvoiceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    //CheckForRepeatedConstituent();
                    //grdSupplierOrderInvoice.Rebind();
                    //ViewState["Set_Edit_Delete_Column"] = true;
                    //BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0], pconst_grdSupplierOrderInvoice_Edit, pconst_grdSupplierOrderInvoice_Delete, pconst_grdSupplierOrderInvoice_SerialNo);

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

        #region CheckForRepeatedItemsContstituent
        private void CheckForRepeatedConstituent()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = i + 1; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdSupplierOrderInvoice_ColIndex_RefDocDetailID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierOrderInvoice_ColIndex_RefDocDetailID].ToString())
                            {
                                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdSupplierOrderInvoice_ColIndex_RefDocReferenceID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierOrderInvoice_ColIndex_RefDocReferenceID].ToString())
                                {
                                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdSupplierOrderInvoice_ColIndex_RefDocSoftwareSubComponentID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSupplierOrderInvoice_ColIndex_RefDocSoftwareSubComponentID].ToString())
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdSupplierOrderInvoice_ColIndex_Delete] = true;
                                    }
                                }
                            }
                        }
                    }
                    ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                    DataSet SQL_MyDataSet_Detail_Information_updated = new DataSet();
                    SQL_MyDataSet_Detail_Information_updated = (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows[i][pconst_grdSupplierOrderInvoice_Delete]) == true)
                        {
                            (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Rows[i].Delete();
                        }
                    }
                    (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).AcceptChanges();
                    //BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0], pconst_grdSupplierOrderInvoice_Edit, pconst_grdSupplierOrderInvoice_Delete, pconst_grdSupplierOrderInvoice_SerialNo);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Common = new WS_DentaSoft.WS_Common();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet);

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                }

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] = SQL_MyDataSet_MultiLanguage_Information;

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                //{
                //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //    {
                //        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //        {
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //    else
                //    {
                //        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //        {
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                //else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //{
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), 0, Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //else
                //{
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (txtTotalAmount.Text == "" || txtTotalAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet);
                    if (
                        (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                        || (Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                    {
                        ViewState["UpdateReferenceData"] = true;
                    }
                    else
                    {
                        ViewState["UpdateReferenceData"] = false;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSupplierOrderInvoice, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0], pconst_grdSupplierOrderInvoice_ItemNatureID, pconst_grdSupplierOrderInvoice_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierOrderInvoice);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                if (dtpPaymentDueDate.SelectedDate != null && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())).Date))
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPaymentDueDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {

                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"];

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        // when transaction date between information locking duration....
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.PM_ACC_TSupplierOrderInvoice_SavingValidations_Reverse(Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]));

                    switch (varReturnValue)
                    {

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven:
                            {
                                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {

                    //Newly added
                    if ((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet) != null && (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdSupplierOrderInvoice_Delete]) == false &&
                                //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                                Convert.ToByte((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                                 BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                                Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCD"]);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }
                    //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                    //        Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                    //       Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchaseTypeGroupcode.Text);
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue),
                                Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                            objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                    {
                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchaseTypeGroupcode.Text);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    /*** Exchange Rate Validation  ***/
                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                    {

                        int varReturnValue = 0;
                        varReturnValue = objWS_Account.PM_ACC_TSupplierOrderInvoice_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfParentPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPaytermID.Value), Convert.ToInt32(hdfPayterm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayterm.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                            Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                        switch (varReturnValue)
                        {

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven:
                                //    {
                                //        ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                        }
                        varReturnValue = 0;
                        varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }



                        if (grdSupplierOrderInvoice.Items.Count > 0)
                        {
                            for (int i = 0; i < grdSupplierOrderInvoice.Items.Count; i++)
                            {
                                if (Convert.ToBoolean((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i]["Delete"]) == false)
                                {
                                    varReturnValue = (objWS_Account.PM_ACC_TSupplierOrderInvoice_SavingValidations_Detail(
                                                    Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                                                    Convert.ToInt16((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_RefDocSoftwareSubComponentID]),
                                                    Convert.ToInt32((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_RefDocID]),
                                                    Convert.ToInt32((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_RefDocReferenceID]),
                                                    Convert.ToInt32((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_RefDocDetailID]),
                                                    Convert.ToDecimal((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_Units]),
                                                    Convert.ToByte((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_ItemNatureID]),
                                                    objLogin_Information.LoginCompanyID,
                                                    Convert.ToInt32((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_ItemID]),
                                                    Convert.ToInt32((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_UOMID]),
                                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                    Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDateTime((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_DRGRDate]),
                                                    Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)));

                                    switch (varReturnValue)
                                    {
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_ItemCode, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_ItemCode, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_ItemCode, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_ItemCode, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_ItemCode, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_UOMCode, true);
                                                }
                                                else
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_UOM, true);
                                                }
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven:
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_UOMCode, true);
                                                }
                                                else
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_UOM, true);
                                                }
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }

                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive:
                                            {
                                                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_RefDocNo, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix:
                                            {
                                                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_Units, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                    }
                                }
                            }
                        }



                        //if (Convert.ToDecimal(txtTotalAmount.Text) != Convert.ToDecimal(ViewState["TotalAmount"]))
                        //{
                        //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        for (int i = 0; i < (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToDecimal((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_Rate_NotCompulsary]) <= 0)
                            {
                                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, i, pconst_grdSupplierOrderInvoice_Rate, true);
                            }
                        }
                    }
                }

                /* Authorize, Reversal Validation */

                /* Reversal Validation */

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"];

                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pm_acc_supplierorderinvoicecategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceToSupplier, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        //protected void dsRefDocSoftwareSubComponentID_Init(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue), objLogin_Information.LoginLanguageID, true);
        //}
        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            Fill_Combo();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbInvoiceCategory.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pm_acc_supplierorderinvoicecategory);
            cmbInvoiceToSupplier.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt16(cmbInvoiceCategory.SelectedValue), objLogin_Information.LoginLanguageID, true);
            cmbReferencedocumenttype.SelectedValue = "5010";//BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            cmbInvoiceToSupplier.SelectedValue = "1";
            currencyChange();

            Set_Value_To_DateTime_Controls();

            SetLoginOrganizationUnitDetail(varSearchNumberingSystem);
            ChangeInvoiceToSupplier();
            if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
            {
                hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt));
            }
            else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
            {
                hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt));
            }
            else
            {
                hdfDRGRSoftwareSubComponentID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        #region SetLoginOrganizationUnitDetail

        private void SetLoginOrganizationUnitDetail(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                if (varSearchNumberingSystem == true)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
            }
            //else if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            //{
            //    DataRow My_DataRow;
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode.Text.Trim(), false, true, txtPurchasingOrganizationCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchasingOrganizationCode.Text, false, true, 0, BL_Common.Common.Enum_SituationID.None);
            //    hdfPurchasingOrganizationID.Value = My_DataRow["ID"].ToString();
            //    txtPurchasingOrganizationCode.Text = My_DataRow["Code"].ToString();
            //    txtPurchasingOrganization.Text = My_DataRow["Description"].ToString();
            //    hdfCompanyID.Value = Convert.ToString(My_DataRow["CompanyID"].ToString() == "" ? objLogin_Information.LoginCompanyID : My_DataRow["CompanyID"]);
            //    hdfOrganizationUnitID.Value = Convert.ToString(My_DataRow["OrganizationUnitID"].ToString() == "" ? objLogin_Information.LoginOrganizationUnitID : My_DataRow["OrganizationUnitID"]);

            //    if (txtPurchasingOrganizationCode.Text == "")
            //    {
            //        txtPurchasingOrganizationCode.ReadOnly = false;
            //        imgbtnPurchasingOrganization.Enabled = true;
            //        Set_Focus_To_Next_Control(txtPurchasingOrganizationCode);
            //    }
            //    else
            //    {
            //        txtPurchasingOrganizationCode.ReadOnly = true;
            //        imgbtnPurchasingOrganization.Enabled = false;
            //        if (varSearchNumberingSystem == true)
            //        {
            //            if (cmbInvoiceCategory.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //            {
            //                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
            //                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //                {
            //                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //                    Set_Numbering_System_ViewState();
            //                }
            //            }
            //            Set_Focus_To_Next_Control(txtPurchasingOrganizationCode);
            //        }
            //    }

            //    ViewState["ImageButtonClicked"] = false;
            //}
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingType.Items.Count == 1 && cmbNumberingType.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion


        protected void Set_Blank_Values()
        {
            ViewState["GrossAmount"] = txtGrossAmount.Text;
            ViewState["TotalItemTCDAmount"] = txtTotalItemTCDAmount.Text;
            ViewState["TotalItemDiscountAmount"] = txtTotalItemDiscountAmount.Text;
        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.Enabled = false;
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.Enabled = false;
            }
            else
            {
                if (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtExchangeRate.Text = "";
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                }
                txtExchangeRate.Enabled = true;
            }
        }


        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceNumber.Font.Bold = true;
                lblInvoiceNumber.Font.Italic = true;
                rqfvInvoiceNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceNumber.Font.Bold = false;
                lblInvoiceNumber.Font.Italic = false;
                rqfvInvoiceNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingType);
        }

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }
        #endregion

        #region Component Search

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierName_TextChanged(sender, e);
        }

        protected void imgbtnAddressClass_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void imgbtnPayterm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTerm_TextChanged(sender, e);
        }

        protected void imgbtnPurchaseTypeGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseTypeGroupcode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNoForm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChanged(sender, e);
        }


        protected void imgbtnDRCrNumberFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDRCrNumberFrom_TextChanged(sender, e);
        }

        protected void imgbtnDRCrNumberTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDRCrNumberTo_TextChanged(sender, e);
        }

        protected void imgbtnLetterOfCredit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtLetterOfCredit_TextChanged(sender, e);
        }

        protected void imgbtnInvoiceNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtInvoiceNumber.Text.Trim(), true, true, txtInvoiceNumber.ID, out My_DataRow);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfInvoiceNumber.Value = My_DataRow["ID"].ToString();
                txtInvoiceNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(txtInvoiceNumber);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnOtherGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOtherGroupTCDCode_TextChanged(sender, e);
        }
        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTSupplierOrderInvoice);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTSupplierOrderInvoice, 12009, 2, "Ar", "Metacube", "Common_i18N");

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.                
                    Set_Default_Value_In_Controls(true);
                    Set_Validator_Error_Message();

                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["SupplierOrderInvoiceID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_FromCurrency"] = false;
                    ViewState["ConfirmationPostBack_SupplierName"] = false;
                    ViewState["UpdateReferenceData"] = false;
                    ViewState["Currency"] = 0;
                    ViewState["OtherGroupTCDID"] = 0;
                    ViewState["OtherGroupTCDCode"] = "";
                    ViewState["OtherGroupTCDDescription"] = "";
                    ViewState["ConfirmationPostBack_OtherTCD"] = false;
                    ViewState["SupplierID"] = "";
                    ViewState["SupplierCode"] = "";
                    ViewState["SupplierDescription"] = "";
                    ViewState["SupplierName"] = "";
                    ViewState["SupplierType"] = "";
                    ViewState["Category"] = "";
                    ViewState["ConfirmationPostBack_Category"] = false;
                    ViewState["ConfirmationPostBack_SupplierType"] = false;

                    Set_Blank_Values();

                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupplierOrderInvoice, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdSupplierOrderInvoice.Columns[pconst_grdSupplierOrderInvoice_ColIndex_Remark1].Visible = true;
                        grdSupplierOrderInvoice.Columns[pconst_grdSupplierOrderInvoice_ColIndex_Item1].Visible = true;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdSupplierOrderInvoice.Columns[pconst_grdSupplierOrderInvoice_ColIndex_Remark1].Visible = false;
                        grdSupplierOrderInvoice.Columns[pconst_grdSupplierOrderInvoice_ColIndex_Item1].Visible = false;
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtInvoiceNumber.Text = Request["TransactionNumber"].ToString();
                        //  ViewState["PaymentDueDate"] = Request["PaymentDueDate"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    //if (!String.IsNullOrEmpty(Request.QueryString["TransactionNumber"]))
                    //{
                    //    ViewState["Search_From_TextChange"] = true;
                    //    txtInvoiceNumber.Text = Request.QueryString["SOITranstionNo"].ToString();
                    //    btnSearch_Click(sender, e);
                    //}
                    btnSave.Visible = false;
                    btnSaveAndAuthorize.Visible = false;
                    btnSave_Top.Visible = false;
                    btnSaveAndAuthorize_Top.Visible = false;
                    Page_Locking_Setup();
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }



        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varSupplierOrderInvoiceID, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varTransactionnumberout = "";
            varSupplierOrderInvoiceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.PM_ACC_TSupplierOrderInvoice_Insert(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? objLogin_Information.LoginOrganizationUnitID.ToString() : hdfOrganizationUnitID.Value),
                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                            Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtInvoiceNumber.Text.Trim(),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())),
                            txtSupplierInvoiceNumber.Text.Trim(),
                            Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                            txtSupplierName.Text.Trim(),
                            Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                            Convert.ToDecimal(txtDRGRExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDRGRExchangeRate.Text.Trim())),
                            Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                            Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value),
                            Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                            Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                            Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                            Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                            Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                            Convert.ToInt32(hdfBankCreditDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailID.Value),
                            Convert.ToInt32(hdfBankCreditDetailReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailReferenceID.Value),
                            Convert.ToInt32(hdfPayterm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayterm.Value),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                            Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet),
                            (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet),
                            (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet).Copy(),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet)),
                            out varTransactionnumberout);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["SupplierOrderInvoiceNo"] = varTransactionnumberout;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;

                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.PM_ACC_TSupplierOrderInvoice_Update(
                            Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                            Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                            txtInvoiceNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            txtSupplierInvoiceNumber.Text.Trim(),
                            Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                            txtSupplierName.Text.Trim(),
                            Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                            Convert.ToDecimal(txtDRGRExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDRGRExchangeRate.Text.Trim())),
                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)),
                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)),
                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDiscountAmount.Text)),
                            Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                            Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                            Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtSuspenseAmount.Text)),
                            Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value),
                            Convert.ToInt32(hdfBankCreditDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailID.Value),
                            Convert.ToInt32(hdfBankCreditDetailReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailReferenceID.Value),
                            Convert.ToInt32(hdfPayterm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayterm.Value),
                            Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], (bool)ViewState["UpdateReferenceData"], varFromAuthorized,
                            (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet), (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet),
                            (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet).Copy(),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet))
                        );

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                }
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record(object sender)
        {
            //if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null) == 0)
            //{
            //    //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
            //    ViewState["StatusID"] = cmbStatus.SelectedValue;
            //    Set_Operation_Button();
            //}
            //else
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            //}

            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet);

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), pvarDataSet_RowCounter);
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

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierOrderInvoice_Reversal, 0, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }

        #endregion

        #region Hold_Record

        protected void Hold_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldFailed)]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region Release_Record

        protected void Release_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSupplier_Order_invoice.rpt"));
            if (objWS_Report.Supplier_Order_Invoice(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SupplierOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] == null || (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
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
                    //ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = null;
                }

                //if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (ViewState["ItemLevelTCDAmount"] != null)
                    {
                        hdfOtherGroupTCDAmount.Value = ViewState["ItemLevelTCDAmount"].ToString();
                    }

                    int varSupplierOrderInvoiceID = 0;
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, sender);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varSupplierOrderInvoiceID, sender);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, sender);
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
                        case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            {
                                Reverse_Record(sender);
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record(sender);
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Hold:
                            {
                                Hold_Record(sender);
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Release:
                            {
                                Release_Record(sender);
                            }
                            break;
                    }
                }
                //}
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] == null ||
                    (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0
                    || Convert.ToInt32((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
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
                    // ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = null;
                }

                //if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varSupplierOrderInvoiceID = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, sender);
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
                                varError_Number = Insert_Record(true, out varSupplierOrderInvoiceID, sender);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
                //}
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.PM_ACC_TSupplierOrderInvoice_Search(
                        0, 0, 0, 0, 0, 0, txtInvoiceNumber.Text.Trim(),
                        objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                        0, 0, "", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.PM_ACC_TSupplierOrderInvoice_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToByte(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                        Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtInvoiceNumber.Text.Trim(),
                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        txtSupplierInvoiceNumber.Text.Trim(),
                        txtReversalNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        txtSupplierName.Text.Trim(),
                        Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                        Convert.ToInt32(hdfPayterm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayterm.Value),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt32(hdfOtherGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDID.Value),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                         Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                        Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        Convert.ToInt32(hdfBankCreditDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailID.Value),
                        Convert.ToInt32(hdfBankCreditDetailReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailReferenceID.Value),
                        Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                        txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] = Sql_MyDataSet;
                    Session["PM_ACC_TSupplierOrderInvoice_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();


                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["GenerateSupplierOrderInvoice"]) == true &&
                    cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)))
                    {

                        lblMessage.Text = lblMessage.Text + " This Supplier Order Invoice is generated automatically from Goods Receipt so editing is not allowed.";
                    }
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_ACC_TSupplierOrderInvoice_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                    Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }


        #region  Grid SupplierOrderInvoice

        protected void grdSupplierOrderInvoice_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSupplierOrderInvoice.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSupplierOrderInvoice, (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail], pconst_grdSupplierOrderInvoice_Edit, pconst_grdSupplierOrderInvoice_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdSupplierOrderInvoice, pconst_grdSupplierOrderInvoice_Units, pconst_grdSupplierOrderInvoice_Rate, pconst_grdSupplierOrderInvoice_RefDocNetRate, pconst_grdSupplierOrderInvoice_RefDocNetRateExcludingOtherTCD,
                    pconst_grdSupplierOrderInvoice_Amount, pconst_grdSupplierOrderInvoice_NetRefDocAmount, pconst_grdSupplierOrderInvoice_RefDocDate, pconst_grdSupplierOrderInvoice_DRGRDate, pconst_grdSupplierOrderInvoice_NetPurchaseAmount, pconst_grdSupplierOrderInvoice_CreationDate, pconst_grdSupplierOrderInvoice_ModificationDate);
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.

        //Grid New Code
        protected void grdSupplierOrderInvoice_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSupplierOrderInvoice.DataSource = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoiceDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdSupplierOrderInvoice_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSupplierOrderInvoice, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSupplierOrderInvoice, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdSupplierOrderInvoice_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);

                (item[pconst_grdSupplierOrderInvoice_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdSupplierOrderInvoice_CurrencyID].Controls[0] as RadComboBox).Enabled = false;

                (item[pconst_grdSupplierOrderInvoice_Units].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSupplierOrderInvoice_Units].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSupplierOrderInvoice_RefDocNetRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSupplierOrderInvoice_RefDocNetRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSupplierOrderInvoice_RefDocNetRateExcludingOtherTCD].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSupplierOrderInvoice_RefDocNetRateExcludingOtherTCD].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSupplierOrderInvoice_NetRefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSupplierOrderInvoice_NetRefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSupplierOrderInvoice_NetPurchaseAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSupplierOrderInvoice_NetPurchaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSupplierOrderInvoice_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSupplierOrderInvoice_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSupplierOrderInvoice_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSupplierOrderInvoice_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSupplierOrderInvoice, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdSupplierOrderInvoice_Rate].Controls[0] as RadNumericTextBox), (item[pconst_grdSupplierOrderInvoice_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSupplierOrderInvoice, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdSupplierOrderInvoice_Rate].Controls[0] as RadNumericTextBox), (item[pconst_grdSupplierOrderInvoice_Remark].Controls[0] as TextBox));
                    }
                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdSupplierOrderInvoice, pconst_grdSupplierOrderInvoice_Units, pconst_grdSupplierOrderInvoice_Rate, pconst_grdSupplierOrderInvoice_RefDocNetRate, pconst_grdSupplierOrderInvoice_RefDocNetRateExcludingOtherTCD,
                    pconst_grdSupplierOrderInvoice_Amount, pconst_grdSupplierOrderInvoice_NetRefDocAmount, pconst_grdSupplierOrderInvoice_NetPurchaseAmount, pconst_grdSupplierOrderInvoice_CreationDate, pconst_grdSupplierOrderInvoice_ModificationDate);

                (item[pconst_grdSupplierOrderInvoice_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdSupplierOrderInvoice_RefDocDate].Controls[0] as TextBox).Text)).ToShortDateString());
                (item[pconst_grdSupplierOrderInvoice_DRGRDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdSupplierOrderInvoice_DRGRDate].Controls[0] as TextBox).Text)).ToShortDateString());
            }

        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdSupplierOrderInvoice_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSupplierOrderInvoice_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, (item[pconst_grdSupplierOrderInvoice_Rate].Controls[0] as TextBox), (item[pconst_grdSupplierOrderInvoice_Units].Controls[0] as TextBox), (item[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox));
            }
        }

        //Grid New Code
        protected void grdSupplierOrderInvoice_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0], pconst_grdSupplierOrderInvoice_Edit, pconst_grdSupplierOrderInvoice_Delete, pconst_grdSupplierOrderInvoice_SerialNo);
                //}
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = null;
                ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = (ViewState["PM_ACC_TSupplierOrderInvoiceDetail_Original"] as DataSet).Copy();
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
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdSupplierOrderInvoice.EditItems.Count != 0 || grdSupplierOrderInvoice.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoiceDetail"];
                ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void grdSupplierOrderInvoice_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            double varItemWiseTotalTCDAmount = 0;
            double varItemwiseTotalDiscountAmount = 0;

            if ((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdSupplierOrderInvoice_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdSupplierOrderInvoice_Amount]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdSupplierOrderInvoice_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdSupplierOrderInvoice_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdSupplierOrderInvoice_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdSupplierOrderInvoice_ItemDiscountAmount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdSupplierOrderInvoice_Amount)
            {
                e.Result = varTotalNetAmount;
                ViewState["GrossAmount"] = varTotalNetAmount.ToString();
                txtGrossAmount.Text = varTotalNetAmount.ToString();

                if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnOtherTCD.Enabled = true;
                    lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");
                }
                else
                {
                    lnkbtnOtherTCD.Enabled = false;
                    lnkbtnOtherTCD.Attributes.Remove("onclick");
                }

            }
            if (e.Column.UniqueName == pconst_grdSupplierOrderInvoice_ItemTCDAmount)
            {
                e.Result = varItemWiseTotalTCDAmount;
                ViewState["TotalItemTCDAmount"] = varItemWiseTotalTCDAmount.ToString();

                //txtTotalItemTCDAmount.Text = varItemWiseTotalTCDAmount.ToString();
            }
            if (e.Column.UniqueName == pconst_grdSupplierOrderInvoice_ItemDiscountAmount)
            {
                e.Result = varItemwiseTotalDiscountAmount;
                ViewState["TotalItemDiscountAmount"] = varItemwiseTotalDiscountAmount.ToString();

                // txtTotalItemDiscountAmount.Text = varItemwiseTotalDiscountAmount.ToString();
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoiceDetail"];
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
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdSupplierOrderInvoice_Delete] = false;
                                DataSet_Row[pconst_grdSupplierOrderInvoice_SupplierOrderInvoiceDetailID] = 0;
                                //DataSet_Row[pconst_grdSupplierOrderInvoice_ActualRate] = grdSupplierOrderInvoice.Items[e.Item.ItemIndex][pconst_grdSupplierOrderInvoice_ActualRate].ToString();

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                                grdSupplierOrderInvoice.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdSupplierOrderInvoice_Edit] = true;
                                ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSupplierOrderInvoice.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierOrderInvoiceDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSupplierOrderInvoice_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSupplierOrderInvoice_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSupplierOrderInvoice_Delete].ToString()));
                    ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_ItemCode)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_UOMCode)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_UOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_Units)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_Units, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_Rate)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_Rate, false);
                }
                if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_Amount)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_Amount, false);
                }
                //if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_ExchangeRate)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_ExchangeRate, false);
                //}
                //if (varColumnUniqueName == pconst_grdSupplierOrderInvoice_GeneralLedgerAccountCode)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSupplierOrderInvoice, varItemIndex, pconst_grdSupplierOrderInvoice_GeneralLedgerAccountCode, false);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierOrderInvoice);
            }
        }
        #endregion

        #endregion

        #region Text Change
        //protected void txtRate_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_BaseAmount].Controls[0] as TextBox).Text =
        //        Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdSupplierOrderInvoice_ExchangeRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSupplierOrderInvoice_ExchangeRate].Controls[0] as RadNumericTextBox).Text) *
        //        Convert.ToDecimal((varGridEditableItem[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox).Text));
        //    if (objLogin_Information.MultiLanguageSupported == true)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierOrderInvoice_GroupTCDCode].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierOrderInvoice_GroupTCD].Controls[0] as TextBox));
        //    }
        //}

        //protected void txtItem_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierOrderInvoice_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.Two);
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

        //    if ((varGridEditableItem[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
        //    {
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
        //    }
        //    else
        //    {
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
        //    }

        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

        //    ViewState["SearchComponentButtonClicked"] = false;
        //    if (((varGridEditableItem[pconst_grdSupplierOrderInvoice_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierOrderInvoice_CurrencyID].Controls[0] as RadComboBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //    }
        //}


        //protected void txtUOM_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow; DataSet My_DataSet = new DataSet();
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSupplierOrderInvoice_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, Convert.ToInt32((varGridEditableItem[pconst_grdSupplierOrderInvoice_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSupplierOrderInvoice_ItemID].Controls[0] as RadNumericTextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"] == "" ? false : My_DataRow["DecimalAllowed"]);

        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).MinValue = 0;
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477;

        //    if ((varGridEditableItem[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
        //    {
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
        //    }
        //    else
        //    {
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
        //        (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
        //    }

        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

        //    ViewState["SearchComponentButtonClicked"] = false;
        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierOrderInvoice_CurrencyID].Controls[0] as RadComboBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //    }
        //}

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtOrganizationUnitCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();


            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                else
                {
                    txtNumberingType.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            else
            {
                if (cmbNumberingType.Items.Count != 0)
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingType.Text = "";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }

            if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
            {
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";

                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                currencyChange();
                hdfSupplierBranchID.Value = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranchDescription.Text = "";


                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, (sender as Control).ID, true);
            }

            ViewState["ImageButtonClicked"] = false;

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            statusChanged();
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

        }

        private void statusChanged()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    //lblReversalNumber.Font.Bold = true;
                    lblReversalDate.Font.Bold = true;
                    //rqfvReversalNumber.Enabled = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    //lblReversalNumber.Font.Bold = false;
                    lblReversalDate.Font.Bold = false;
                    //rqfvReversalNumber.Enabled = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                //lblReversalNumber.Font.Bold = false;
                lblReversalDate.Font.Bold = false;
                //rqfvReversalNumber.Enabled = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (grdSupplierOrderInvoice.Items.Count > 0 && hdfRefDocNoID.Value != "")
            //Nikhil
            if (grdSupplierOrderInvoice.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_FromCurrency"] = true;
                return;
            }
            ViewState["Currency"] = cmbReferencedocumenttype.SelectedValue;

            currencyChange();
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            Set_Focus_To_Next_Control(sender as Control);
        }


        //protected void cmbCurrencyGrid_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
        //    RadComboBox cmbCurrency = varGridEditableItem[pconst_grdSupplierOrderInvoice_CurrencyID].Controls[0] as RadComboBox;
        //    RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdSupplierOrderInvoice_ExchangeRate].Controls[0] as RadNumericTextBox;
        //    txtExchangeRate.Text = "";

        //    if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
        //    {
        //        txtExchangeRate.Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
        //        txtExchangeRate.ReadOnly = true;
        //        txtExchangeRate.BorderStyle = BorderStyle.None;

        //    }
        //    else
        //    {
        //        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(txtInvoiceDate.Text == "" ? objLogin_Information.NullDate : txtInvoiceDate.Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
        //        txtExchangeRate.ReadOnly = false;
        //        txtExchangeRate.BorderStyle = BorderStyle.Solid;

        //    }
        //    (varGridEditableItem[pconst_grdSupplierOrderInvoice_BaseAmount].Controls[0] as TextBox).Text =
        //        Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdSupplierOrderInvoice_ExchangeRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSupplierOrderInvoice_ExchangeRate].Controls[0] as RadNumericTextBox).Text) *
        //        Convert.ToDecimal((varGridEditableItem[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSupplierOrderInvoice_Amount].Controls[0] as TextBox).Text));

        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox));
        //}


        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //if (grdSupplierOrderInvoice.Items.Count > 0)
                //{
                //    BL_Common.Error_Message.ShowConfirm((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                //    ViewState["ConfirmationPostBack"] = true;
                //    return;
                //}

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierCode.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
                hdfSupplierID.Value = My_DataRow["ID"].ToString();
                txtSupplierCode.Text = My_DataRow["Code"].ToString();
                txtSupplierDescription.Text = My_DataRow["Description"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();

                ViewState["SupplierID"] = hdfSupplierID.Value.ToString();
                ViewState["SupplierCode"] = txtSupplierCode.Text.ToString();
                ViewState["SupplierDescription"] = txtSupplierDescription.Text.ToString();

                hdfSupplierBranchID.Value = My_DataRow["BranchID"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtSupplierBranchDescription.Text = My_DataRow["Branch"].ToString();

                if (hdfSupplierID.Value != "")
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.One);

                    if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfPayterm.Value = My_DataRow["PayTermID"].ToString();
                        txtPayterm.Text = My_DataRow["ParentPayTermCode"].ToString();
                        txtPaytermDesc.Text = My_DataRow["ParentPayTerm"].ToString();
                    }

                    //if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    //    txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                    //    txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
                    //}

                }

                currencyChange();
                //Set_Focus_To_Next_Control(txtSupplierCode);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (grdSupplierOrderInvoice.Items.Count > 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_SupplierName"] = true;
            //    return;
            //}

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
            txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
            Set_Focus_To_Next_Control(txtSupplierName);
            ViewState["SupplierName"] = txtSupplierName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPayTerm_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayterm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayterm.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayterm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayterm.ID, out My_DataRow, 0, 0, txtPayterm.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_Common_Status.Activate, true, false, true, true, BL_Common.Common.Enum_SituationID.None);
            hdfPayterm.Value = My_DataRow["ID"].ToString();
            txtPayterm.Text = My_DataRow["Code"].ToString();
            txtPaytermDesc.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtPayterm);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow, 0, txtGroupTCDCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtTCDAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "0";
                txtAdjustmentAmount.Text = "";

                grdInvoiceTCD.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
        }


        protected void txtOtherGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOtherGroupTCDID.Value != "" && hdfOtherGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfOtherGroupTCDAmount.Value != "" && hdfOtherGroupTCDAmount.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OtherTCD"] = true;
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtOtherGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOtherGroupTCDCode.ID, out My_DataRow, 0, txtOtherGroupTCDCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            hdfOtherGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtOtherGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtOtherGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;

            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                lnkbtnOtherTCD.Enabled = true;
                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
            }
            else
            {
                ViewState["ItemLevelTCDAmount"] = null;
                hdfOtherGroupTCDAmount.Value = "";
                lnkbtnOtherTCD.Enabled = false;
                lnkbtnOtherTCD.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
            }

        }


        protected void txtSupplierBranchCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            if (hdfSupplierID.Value != "" && hdfSupplierID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtSupplierBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, txtSupplierBranchCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfSupplierBranchID.Value = My_DataRow["ID"].ToString();
                txtSupplierBranchCode.Text = My_DataRow["Code"].ToString();
                txtSupplierBranchDescription.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                Set_Focus_To_Next_Control(txtSupplierBranchCode);
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }

        //protected void txtPurchaseTypeGroupcode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, true, false);
        //    hdfPurchaseTypeGroupID.Value = My_DataRow["ID"].ToString();
        //    txtPurchaseTypeGroupcode.Text = My_DataRow["Code"].ToString();
        //    txtPurchaseTypeGroup.Text = My_DataRow["Description"].ToString();
        //    ViewState["ImageButtonClicked"] = false;
        //    Set_Focus_To_Next_Control(sender as Control);

        //}
        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, txtReversalNumber.Text, 0, 0, "", false, BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfRevarsalSupplierOrderInvoiceID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtLetterOfCredit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail, txtLetterOfCredit.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtLetterOfCredit.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail_LaterOfCredit, Convert.ToInt32(hdfBankCreditDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCreditDetailID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtLetterOfCredit.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfBankCreditDetailID.Value = My_DataRow["ID"].ToString();
            hdfBankCreditDetailReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtLetterOfCredit.Text = My_DataRow["TransactionNumber"].ToString();

            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (cmbInvoiceCategory.SelectedValue == "" || cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
            }

            if (grdSupplierOrderInvoice.Items.Count > 0 && hdfRefDocNoID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDoc"] = true;
                return;
            }

            if (txtSupplierCode.Text == "")
            {
                ajxmngr.Alert("Please Provide Supplier.");
                txtRefDocNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }

            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
            }
            else
            {
                DataRow My_DataRow = null;
                if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
                {
                    if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                        ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo.Text.Trim(), false,
                        Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0, Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value), objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
                        txtRefDocNo.Text.Trim(), Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(),
                        BL_Common.Common.Enum_SituationID.Six);

                        hdfDRCrNumberFromID.Value = My_DataRow["GoodsReceiptID"].ToString();
                        hdfDRCrNumberFromReferenceID.Value = My_DataRow["GRReferenceID"].ToString();
                        txtDRCrNumberFrom.Text = My_DataRow["GRTransactionnumber"].ToString();
                        txtDRCrNumberTo.Text = My_DataRow["GRTransactionnumber"].ToString();
                    }
                    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                            objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), BL_Common.Common.Enum_SituationID.Three);
                    }
                    else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                            objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), BL_Common.Common.Enum_SituationID.Three);
                    }
                }
                else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
                {
                    if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                            objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.Five);
                    }
                }

                hdfRefDocNoID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["RefDocNo"] = txtRefDocNo.Text.Trim();

                if ((My_DataRow["TransactionDate"]).ToString() == "")
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                }
                ViewState["ImageButtonClicked"] = false;

                if (Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value) != 0)
                {
                    SearcRelatedInformation();
                }

                Set_Focus_To_Next_Control(sender as Control);
            }
        }
        private void SearcRelatedInformation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), Convert.ToByte(cmbInvoiceToSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceToSupplier.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.Six);
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), BL_Common.Common.Enum_SituationID.Two);
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), BL_Common.Common.Enum_SituationID.Two);
            }
            hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            currencyChange();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());
            txtDRGRExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());
        }
        protected void txtDRCrNumberFrom_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (cmbReferencedocumenttype.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Ref. doc. type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                return;
            }

            if (txtRefDocNo.Text == "")
            {
                ajxmngr.Alert("Please Provide Ref. doc. no");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                return;
            }

            if (cmbInvoiceCategory.SelectedValue == "" || cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
            }
            else
            {
                DataRow My_DataRow = null;
                if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtDRCrNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDRCrNumberFrom.ID, out My_DataRow,
                        objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDRCrNumberFrom.Text.Trim(), false, BL_Common.Common.Enum_SituationID.Four,
                        hdfSupplierID.Value, hdfRefDocNoID.Value, hdfRefDocReferenceID.Value);
                    hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt));
                }
                else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtDRCrNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDRCrNumberFrom.ID, out My_DataRow,
                       objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDRCrNumberFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                    hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt));
                }

                hdfDRCrNumberFromID.Value = My_DataRow["ID"].ToString();
                hdfDRCrNumberFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtDRCrNumberFrom.Text = My_DataRow["Transactionnumber"].ToString();

                ViewState["ImageButtonClicked"] = false;

                Set_Focus_To_Next_Control(sender as Control);

            }

        }

        protected void txtDRCrNumberTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbReferencedocumenttype.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Ref. doc. type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                return;
            }

            if (txtRefDocNo.Text == "")
            {
                ajxmngr.Alert("Please Provide Ref. doc. no");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                return;
            }

            if (cmbInvoiceCategory.SelectedValue == "" || cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
            }
            else
            {
                DataRow My_DataRow = null;
                if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtDRCrNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDRCrNumberTo.ID, out My_DataRow,
                        objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDRCrNumberTo.Text.Trim(), false, BL_Common.Common.Enum_SituationID.Four,
                        hdfSupplierID.Value, hdfRefDocNoID.Value, hdfRefDocReferenceID.Value);

                    hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt));
                }
                else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtDRCrNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDRCrNumberTo.ID, out My_DataRow,
                       objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDRCrNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);

                    hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt));
                }

                hdfDRCrNumberToID.Value = My_DataRow["ID"].ToString();
                hdfDRCrNumberToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtDRCrNumberTo.Text = My_DataRow["Transactionnumber"].ToString();

                ViewState["ImageButtonClicked"] = false;

                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] == null ? null : (ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet));

                if ((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                }

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, true);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                }
                ViewState["Set_Edit_Delete_Column"] = true;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        #endregion


        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbInvoiceToSupplier.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbInvoiceToSupplier.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
            else
            {
                btnAddressDetail.Enabled = false;
                btnAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }

        }

        protected void cmbInvoiceCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Nikhil
            if (grdSupplierOrderInvoice.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Category"] = true;
                return;
            }

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt16(cmbInvoiceCategory.SelectedValue), objLogin_Information.LoginLanguageID, false);
            cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            RefDocTypeChange();
            ViewState["Category"] = cmbInvoiceCategory.SelectedValue;
            Set_Atribute_For_Search_Component_And_Link_Window_CategoryWise();
            if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
            {
                hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt));
            }
            else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
            {
                hdfDRGRSoftwareSubComponentID.Value = Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt));
            }
            else
            {
                hdfDRGRSoftwareSubComponentID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            Set_Focus_To_Next_Control(cmbInvoiceCategory);
        }

        protected void cmbReferencedocumenttype_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (grdSupplierOrderInvoice.Items.Count > 0 && hdfRefDocNoID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Referencedocumenttype"] = true;
                return;
            }
            ViewState["Referencedocumenttype"] = cmbReferencedocumenttype.SelectedValue;
            txtRefDocNo.Text = "";
            hdfRefDocNoID.Value = "";
            hdfRefDocReferenceID.Value = "";
            txtRefDocDate.Text = "";

            hdfDRCrNumberFromReferenceID.Value = "";
            hdfDRCrNumberFromID.Value = "";
            txtDRCrNumberFrom.Text = "";

            txtDRCrNumberTo.Text = "";
            hdfDRCrNumberToID.Value = "";
            hdfDRCrNumberToReferenceID.Value = "";

            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            Set_Focus_To_Next_Control(cmbReferencedocumenttype);
        }

        protected void cmbInvoiceToSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Nikhil
            //if (grdSupplierOrderInvoice.Items.Count > 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_SupplierType"] = true;
            //    return;
            //}
            ChangeInvoiceToSupplier();
            RefDocTypeChange();
            ViewState["SupplierType"] = cmbInvoiceCategory.SelectedValue;
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

            Set_Focus_To_Next_Control(cmbInvoiceToSupplier);
        }

        //protected void cmbPaymentmode_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    ChangePaymentMode();
        //    Set_Focus_To_Next_Control(cmbPaymentmode);
        //}

        //private void ChangePaymentMode()
        //{
        //    if ((cmbPaymentmode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //            && (Convert.ToByte(cmbPaymentmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbPaymentmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
        //    {
        //        txtInstrumentNo.ReadOnly = false;
        //        txtInstrumentDate.Enabled = true;
        //    }
        //    else
        //    {
        //        txtInstrumentNo.ReadOnly = true;
        //        txtInstrumentDate.Enabled = false;
        //    }
        //}

        private void ChangeInvoiceToSupplier()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranchDescription.Text = "";
                hdfSupplierBranchID.Value = "";

                txtSupplierName.ReadOnly = false;
                imgbtnSupplierName.Enabled = true;
                rqfvSupplierName.Enabled = true;
                // rqfvSupplierNameDetail.Enabled = true;


                txtSupplierBranchCode.ReadOnly = true;
                imgbtnAddressClass.Enabled = false;


                txtSupplierCode.ReadOnly = true;
                imgbtnSupplierCode.Enabled = false;
                rqvfSupplierCode.Enabled = false;
                //rqfvSupplierCodeDetail.Enabled = false;

                lblSupplierName.Font.Bold = true;
                lblSupplierCode.Font.Bold = false;
                //lblAddressClass.Font.Bold = false;

                cmbAddress.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbInvoiceToSupplier.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnAddressDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
                }
                else
                {
                    btnAddressDetail.Enabled = false;
                    btnAddressDetail.Attributes.Remove("onclick");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
                }
            }
            else if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtSupplierName.Text = "";

                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                rqfvSupplierName.Enabled = false;
                // rqfvSupplierNameDetail.Enabled = false;

                txtSupplierBranchCode.ReadOnly = false;
                imgbtnAddressClass.Enabled = true;


                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                rqvfSupplierCode.Enabled = true;
                //rqfvSupplierCodeDetail.Enabled = true;

                lblSupplierName.Font.Bold = false;
                lblSupplierCode.Font.Bold = true;
                //lblAddressClass.Font.Bold = true;

                cmbAddress.Enabled = false;
                cmbAddress.Items.Clear();
            }
            else
            {
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierName.Text = "";
                txtSupplierBranchCode.Text = "";
                txtSupplierBranchDescription.Text = "";
                hdfSupplierBranchID.Value = "";


                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                rqfvSupplierName.Enabled = false;
                //rqfvSupplierNameDetail.Enabled = false;

                txtSupplierBranchCode.ReadOnly = false;
                imgbtnAddressClass.Enabled = true;


                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                rqvfSupplierCode.Enabled = true;
                //rqfvSupplierCodeDetail.Enabled = true;

                lblSupplierName.Font.Bold = false;
                lblSupplierCode.Font.Bold = true;
                //lblAddressClass.Font.Bold = true;

                cmbAddress.Enabled = false;
                cmbAddress.Items.Clear();
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        private void RefDocTypeChange()
        {
            if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
            {
                if (Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    foreach (RadComboBoxItem itm in cmbReferencedocumenttype.Items)
                    {
                        if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }
                }
                else
                {
                    foreach (RadComboBoxItem itm in cmbReferencedocumenttype.Items)
                    {
                        if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip).ToString())
                        {
                            itm.Enabled = true;
                        }
                    }
                }
            }
        }
        #region set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbInvoiceCategory.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbInvoiceCategory.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtInvoiceNumber || sender == imgbtnInvoiceNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNumber);
                }
                else if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbInvoiceCategory.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == dtpInvoiceDate)
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbInvoiceCategory.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == cmbInvoiceCategory)
            {
                if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbInvoiceCategory.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtPurchaseTypeGroupcode || sender == imgbtnPurchaseTypeGroup)
            {
                if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }

            else if (sender == cmbInvoiceToSupplier)
            {
                if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else if (txtSupplierBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                    }
                }
                else if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtSupplierCode || sender == imgbtnSupplierCode)
            {
                if (cmbInvoiceToSupplier.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbInvoiceToSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (txtSupplierCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtSupplierBranchCode || sender == imgbtnAddressClass)
            {
                if (txtSupplierBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtSupplierName || sender == imgbtnSupplierName)
            {
                if (txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtExchangeRate)
            {
                if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtPayterm || sender == imgbtnPayterm)
            {
                if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtGroupTCDCode || sender == imgbtnGroupTCD)
            {
                if (txtGroupTCDCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
                else if (txtPayterm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                }
                //else if (txtTotalAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalAmount);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtLetterOfCredit || sender == imgbtnLetterOfCredit)
            {
                if (txtLetterOfCredit.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLetterOfCredit);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == cmbReferencedocumenttype)
            {
                if (cmbReferencedocumenttype.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (txtRefDocDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
                }

                else if (txtDRCrNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberFrom);
                }
                else if (txtDRCrNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            else if (sender == txtRefDocNo || sender == imgbtnRefDocNo)
            {
                if (txtRefDocNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                //else if (txtRefDocNoTo.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                //}
                else if (txtRefDocDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
                }
                //else if (txtRefDocDateto.Text == null)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateto);
                //}
                else if (txtDRCrNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberFrom);
                }
                else if (txtDRCrNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }

            else if (sender == txtDRCrNumberFrom || sender == imgbtnDRCrNumberFrom)
            {
                if (txtDRCrNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberFrom);
                }
                else if (txtDRCrNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            else if (sender == txtDRCrNumberTo || sender == imgbtnDRCrNumberTo)
            {
                if (txtDRCrNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDRCrNumberTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region btnSearchComponent_Click

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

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

        #endregion

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }

        }
        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), (ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtInvoiceNumber.Text = ViewState["SupplierOrderInvoiceNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierOrderInvoiceNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierOrderInvoiceNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierOrderInvoiceNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierOrderInvoiceNo"];
                                }
                            }
                            ViewState["SupplierOrderInvoiceNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                txtSupplierCode_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            }
                            else
                            {
                                // hdfSupplierID.Value = ViewState["SupplierID"].ToString();
                                txtSupplierCode.Text = ViewState["SupplierCode"].ToString();
                                // txtSupplierDescription.Text = ViewState["SupplierDescription"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            }

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdSupplierOrderInvoice.ID.ToString(), false);
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDoc"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                txtRefDocNo_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                            }
                            else
                            {
                                txtRefDocNo.Text = ViewState["RefDocNo"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                            }

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdSupplierOrderInvoice.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_RefDoc"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierName"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        if ((bool)ViewState["ScreenInEditMode"] == true)
                        //        {
                        //            ViewState["UpdateReferenceData"] = true;
                        //        }
                        //        Set_Grid_Value_From_DataSet(0, 0, true, false);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                        //    }
                        //    else
                        //    {
                        //        txtSupplierName.Text = ViewState["SupplierName"].ToString();
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                        //    }
                        //    ViewState["ConfirmationPostBack_SupplierName"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";

                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierName.ID.ToString(), false);
                        //}

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierType"]) == true)
                        {

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {


                                //txtRefDocNo.Text = "";
                                //hdfRefDocNoID.Value = "";
                                //hdfRefDocReferenceID.Value = "";
                                //txtRefDocDate.Text = "";

                                //txtRefDocNoTo.Text = "";
                                //hdfRefDocNoToID.Value = "";
                                //hdfRefDocNoToReferenceID.Value = "";
                                //txtRefDocDateto.Text = "";

                                //hdfDRCrNumberFromReferenceID.Value = "";
                                //hdfDRCrNumberFromID.Value = "";
                                //txtDRCrNumberFrom.Text = "";

                                //txtDRCrNumberTo.Text = "";
                                //hdfDRCrNumberToID.Value = "";
                                //hdfDRCrNumberToReferenceID.Value = "";

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                cmbInvoiceToSupplier_SelectedIndexChanged(sender, e);
                                currencyChange();
                                Set_Focus_To_Next_Control(cmbInvoiceToSupplier);
                            }
                            else
                            {
                                cmbInvoiceToSupplier.SelectedValue = ViewState["SupplierType"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbInvoiceToSupplier.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdSupplierOrderInvoice.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_SupplierType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_FromCurrency"]) == true)
                        {

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {


                                //txtRefDocNo.Text = "";
                                //hdfRefDocNoID.Value = "";
                                //hdfRefDocReferenceID.Value = "";
                                //txtRefDocDate.Text = "";

                                //txtRefDocNoTo.Text = "";
                                //hdfRefDocNoToID.Value = "";
                                //hdfRefDocNoToReferenceID.Value = "";
                                //txtRefDocDateto.Text = "";

                                //hdfDRCrNumberFromReferenceID.Value = "";
                                //hdfDRCrNumberFromID.Value = "";
                                //txtDRCrNumberFrom.Text = "";

                                //txtDRCrNumberTo.Text = "";
                                //hdfDRCrNumberToID.Value = "";
                                //hdfDRCrNumberToReferenceID.Value = "";

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                ViewState["Currency"] = cmbCurrency.SelectedValue;
                                currencyChange();
                                Set_Focus_To_Next_Control(cmbCurrency);
                            }
                            else
                            {
                                cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdSupplierOrderInvoice.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_FromCurrency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Referencedocumenttype"]) == true)
                        {

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtRefDocNo.Text = "";
                                hdfRefDocNoID.Value = "";
                                hdfRefDocReferenceID.Value = "";
                                txtRefDocDate.Text = "";

                                hdfDRCrNumberFromReferenceID.Value = "";
                                hdfDRCrNumberFromID.Value = "";
                                txtDRCrNumberFrom.Text = "";

                                txtDRCrNumberTo.Text = "";
                                hdfDRCrNumberToID.Value = "";
                                hdfDRCrNumberToReferenceID.Value = "";

                                Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
                                Set_Focus_To_Next_Control(cmbReferencedocumenttype);

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                ViewState["Currency"] = cmbCurrency.SelectedValue;
                                currencyChange();
                            }
                            else
                            {
                                cmbReferencedocumenttype.SelectedValue = ViewState["Referencedocumenttype"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbReferencedocumenttype.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdSupplierOrderInvoice.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_Referencedocumenttype"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OtherTCD"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfOtherGroupTCDAmount.Value = "";
                                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] = null;
                                txtOtherGroupTCDCode_TextChanged(sender, e);
                            }
                            else
                            {
                                //hdfOtherGroupTCDID.Value = ViewState["OtherGroupTCDID"].ToString();
                                txtOtherGroupTCDCode.Text = ViewState["OtherGroupTCDCode"].ToString();
                                //txtOtherGroupTCDDescription.Text = ViewState["OtherGroupTCDDescription"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                            }
                            ViewState["ConfirmationPostBack_OtherTCD"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOtherGroupTCDCode.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Category"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                cmbInvoiceCategory_SelectedIndexChanged(sender, e);
                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                                txtGrossAmount.Text = "";
                                txtTCDAmount.Text = "";
                                txtTotalItemTCDAmount.Text = "";
                                txtAdjustmentAmount.Text = "";
                                txtTotalItemDiscountAmount.Text = "";
                                txtSuspenseAmount.Text = "";
                                txtDiscountAmount.Text = "";
                                txtNetAmount.Text = "";
                                txtNetAmountExcludingOH.Text = "";
                                //Set_Focus_To_Next_Control(cmbInvoiceCategory);
                            }
                            else
                            {
                                cmbInvoiceCategory.SelectedValue = ViewState["Category"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                            }
                            ViewState["ConfirmationPostBack_Category"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbInvoiceCategory.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdSupplierOrderInvoice.ID.ToString(), false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {



                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                //    {
                                //        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                //        if (varSearchComponent_Grid[2] == grdSupplierOrderInvoice.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierOrderInvoice_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdSupplierOrderInvoice_ItemCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_ItemID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_ItemCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Item].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOMID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOMCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOM].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_StandardCost].Controls[0] as RadNumericTextBox);

                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                //                if (((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                //                {
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                //                }
                                //                else
                                //                {
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                //                }

                                //                ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                                //                ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                                //                if ((((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_CurrencyID].Controls[0] as RadComboBox));
                                //                }
                                //                else
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_ItemCode].Controls[0] as TextBox));
                                //                }

                                //                hdfSearchComponent.Value = "";
                                //            }
                                //            Session["grdSupplierOrderInvoice_Row"] = null;
                                //        }
                                //    }
                                //    break;


                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                //    {
                                //        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                //        if (varSearchComponent_Grid[2] == grdSupplierOrderInvoice.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSupplierOrderInvoice_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdSupplierOrderInvoice_UOMCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOMID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOMCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOM].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox);

                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //                if (((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                //                {
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                //                }
                                //                else
                                //                {
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                //                    ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                //                }

                                //                ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                                //                ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                                //                if ((((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_CurrencyID].Controls[0] as RadComboBox));
                                //                }
                                //                else
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOMCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSupplierOrderInvoice_UOM].Controls[0] as TextBox));
                                //                    }
                                //                }

                                //                hdfSearchComponent.Value = "";
                                //            }
                                //            Session["grdSupplierOrderInvoice_Row"] = null;
                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_TBankCreditDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtLetterOfCredit.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankCreditDetailID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtLetterOfCredit);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfBankCreditDetailReferenceID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                            if (hdfBankCreditDetailID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPaymentDueDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLetterOfCredit);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {

                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                                else
                                                {
                                                    txtNumberingType.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                                }

                                            }
                                            else
                                            {
                                                if (cmbNumberingType.Items.Count != 0)
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingType.Text = "";
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayterm.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayterm);
                                            varControlArrayList.Add(txtPayterm);
                                            varControlArrayList.Add(txtPaytermDesc);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtPayterm);
                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtPurchaseTypeGroupcode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfPurchaseTypeGroupID);
                                //            varControlArrayList.Add(txtPurchaseTypeGroupcode);
                                //            varControlArrayList.Add(txtPurchaseTypeGroup);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //            Set_Focus_To_Next_Control(txtPurchaseTypeGroupcode);
                                //        }

                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup:
                                    {
                                        DataSet DataSet_Get_TCDPurchaseSale = new DataSet();
                                        if (varSearchComponent[2].ToString() == txtPurchaseTypeGroupcode.ID.ToString())
                                        {
                                            ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
                                            varControlArrayList.Add(hdfPurchaseTypeGroupID);
                                            varControlArrayList.Add(txtPurchaseTypeGroupcode);
                                            varControlArrayList.Add(txtPurchaseTypeGroup);
                                            varControlArrayList.Add(hdfTCDID);
                                            varControlArrayList.Add(hdfTCDCode);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_15, varSearchComponent.Length);
                                            if (hdfPurchaseTypeGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);

                                            }
                                            else
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplierDescription);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranchDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfSupplierID.Value != "")
                                            {
                                                DataRow My_DataRow;

                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.One);
                                                hdfPayterm.Value = My_DataRow["PayTermID"].ToString();
                                                txtPayterm.Text = My_DataRow["ParentPayTermCode"].ToString();
                                                txtPaytermDesc.Text = My_DataRow["ParentPayTerm"].ToString();

                                                //hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                //txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                                                //txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();

                                            }

                                            currencyChange();

                                            Set_Focus_To_Next_Control(txtSupplierCode);

                                            ViewState["SupplierID"] = hdfSupplierID.Value.ToString();
                                            ViewState["SupplierCode"] = txtSupplierCode.Text.ToString();
                                            ViewState["SupplierDescription"] = txtSupplierDescription.Text.ToString();
                                        }

                                        if (varSearchComponent[2].ToString() == txtSupplierName.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtSupplierName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSupplierName);
                                            ViewState["SupplierName"] = txtSupplierName.Text.ToString();
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranchDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSupplierBranchCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCDDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtGroupTCDCode);
                                        }


                                        if (hdfGroupTCDID.Value != "")
                                        {
                                            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                        }
                                        else
                                        {
                                            Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false);
                                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                            txtTCDAmount.Text = "";
                                            txtDiscountAmount.Text = "";
                                            txtNetAmount.Text = "0";
                                            txtAdjustmentAmount.Text = "";
                                            grdInvoiceTCD.Rebind();
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                        }

                                        /*if (varSearchComponent[2].ToString() == txtOtherGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOtherGroupTCDID);
                                            varControlArrayList.Add(txtOtherGroupTCDCode);
                                            varControlArrayList.Add(txtOtherGroupTCDDescription);
                                          //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["OtherGroupTCDID"] = hdfOtherGroupTCDID.Value;
                                            if (txtOtherGroupTCDDescription.Text != "" && txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                            {
                                                lnkbtnOtherTCD.Enabled = true;
                                                lnkbtnOtherTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice) + "," + Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + ",'" + dtpInvoiceDate.SelectedDate.ToString() + "','" + hdfOtherGroupTCDID.Value + "','" + txtOtherGroupTCDCode.Text + "','" + txtOtherGroupTCDDescription.Text + "','" + txtGrossAmount.Text + "'," + 0 + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER) + ")");

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOtherTCD);
                                            }
                                            else
                                            {
                                                ViewState["ItemLevelTCDAmount"] = null;
                                                hdfOtherGroupTCDAmount.Value = "";
                                                lnkbtnOtherTCD.Enabled = false;
                                                lnkbtnOtherTCD.Attributes.Remove("onclick");
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherGroupTCDCode);
                                            }
                                        }*/
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierBranchID);
                                            varControlArrayList.Add(txtSupplierBranchCode);
                                            varControlArrayList.Add(txtSupplierBranchDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSupplierBranchCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocNoID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(txtRefDocDate);
                                            varControlArrayList.Add(hdfDRCrNumberFromID);
                                            varControlArrayList.Add(hdfDRCrNumberFromReferenceID);
                                            varControlArrayList.Add(txtDRCrNumberFrom);
                                            varControlArrayList.Add(null);

                                            ViewState["RefDocNo"] = txtRefDocNo.Text.Trim();
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            txtDRCrNumberTo.Text = txtDRCrNumberFrom.Text;

                                            if (Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value) != 0)
                                            {
                                                SearcRelatedInformation();
                                            }
                                            else
                                            {
                                                hdfGroupTCDID.Value = "";
                                                txtGroupTCDCode.Text = "";
                                                txtGroupTCDDescription.Text = "";
                                            }

                                            Set_Focus_To_Next_Control(txtRefDocNo);

                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDRCrNumberFrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDRCrNumberFromID);
                                            varControlArrayList.Add(hdfDRCrNumberFromReferenceID);
                                            varControlArrayList.Add(txtDRCrNumberFrom);
                                            if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
                                            {
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            }
                                            else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
                                            {
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            }

                                            Set_Focus_To_Next_Control(txtDRCrNumberFrom);

                                        }
                                        else if (varSearchComponent[2].ToString() == txtDRCrNumberTo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDRCrNumberToID);
                                            varControlArrayList.Add(hdfDRCrNumberToReferenceID);
                                            varControlArrayList.Add(txtDRCrNumberTo);
                                            if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Regular_Invoice)
                                            {
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            }
                                            else if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue) == (short)BL_Common.Common.Enum_Auto_pm_acc_supplierorderinvoicecategory.Dropship_Invoice)
                                            {
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            }

                                            Set_Focus_To_Next_Control(txtDRCrNumberTo);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                                    {
                                        if (varSearchComponent[2].ToString() == txtInvoiceNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfInvoiceNumber);
                                            varControlArrayList.Add(txtInvoiceNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (hdfInvoiceNumber.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtInvoiceNumber);
                                            }
                                        }


                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRevarsalSupplierOrderInvoiceID);
                                            varControlArrayList.Add(txtReversalNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            //if (hdfInvoiceNumber.Value != "")
                                            //{
                                            //    ViewState["Search_From_TextChange"] = true;
                                            //    btnSearch_Click(sender, e);
                                            //}
                                            //else
                                            //{
                                            //    Set_Focus_To_Next_Control(txtInvoiceNumber);
                                            //}
                                            Set_Focus_To_Next_Control(txtReversalNumber);
                                        }

                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }
        //>>


        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool varCallingFromQuickSearch)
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
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varCallingFromQuickSearch == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), Convert.ToInt32(hdfRefDocNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocNoID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool varCallingFromQuickSearch)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varCallingFromQuickSearch) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                    if (txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        objWS_General = new WS_DentaSoft.WS_General();
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                        grdInvoiceTCD.Rebind();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                    //if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                    // {
                    grdInvoiceTCD.Items[i].Edit = true;
                    //  }
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Account);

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
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        //Change
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdSupplierOrderInvoice_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdSupplierOrderInvoice_Amount].ToString());
                    }
                    if (Convert.ToByte(row["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdSupplierOrderInvoice_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdSupplierOrderInvoice_Amount].ToString());
                    }
                    if (Convert.ToBoolean(row["HasEffectOnNetRate"]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdSupplierOrderInvoice_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdSupplierOrderInvoice_Amount].ToString());
                    }

                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());

                    decimal varNetAmount = (Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                        (objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])));

                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetAmount.ToString());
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
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Amount, pconst_grdInvoiceTCD_Percentage);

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

            ViewState["SearchComponentButtonClicked"] = false;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForSupplierIsMandatory()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString() + (i + 1).ToString());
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);

                return;
            }

            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
            {
                if (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] == null || (ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false);
                }

                //if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    ViewState["SupplierOrderInvoiceDetail_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                    CalculateTCDAmount((ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] as DataSet), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)));
                }
            }

            if ((txtExchangeRate.Text != "") && (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                txtNetAmountExcludingOH.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))) + Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value)));

                //if (Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value) != 0)
                //{
                //    txtNetAmountExcludingOH.Text = Convert.ToString((Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text)) - Convert.ToDecimal(hdfOtherGroupTCDAmount.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOtherGroupTCDAmount.Value));
                //}
                //else
                //{
                //    txtNetAmountExcludingOH.Text = "";
                //}
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                return;
            }
        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDAmount, double varGrossAmount)
        {
            if (ViewState["ItemLevelTCDAmount"] != null)
            {
                hdfOtherGroupTCDAmount.Value = ViewState["ItemLevelTCDAmount"].ToString();
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_Amount]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoiceDetail].Rows[i][pconst_grdSupplierOrderInvoice_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                }
            }

            ViewState["PM_ACC_TSupplierOrderInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
        }


        # endregion

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtInvoiceDate.ID)
        //    {
        //        calInvoiceDate.VisibleDate = varDate;
        //        calInvoiceDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtPaymentDueDate.ID)
        //    {
        //        calPaymentDueDate.VisibleDate = varDate;
        //        calPaymentDueDate.SelectedDate = varDate;
        //    }
        //}

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Focus_To_Next_Control(sender as TextBox);
                    //Set_Calendar_Property((sender as TextBox), varSelectedDate);
                }
            }
            catch (Exception ex)
            {
                (sender as TextBox).Text = "";
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calInvoiceDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtInvoiceDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calPaymentDueDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pcePaymentDueDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calPaymentDueDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtPaymentDueDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        protected void txtPurchaseTypeGroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet DataSet_Get_TCDPurchaseSale = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID);

            hdfPurchaseTypeGroupID.Value = My_DataRow["ID"].ToString();
            txtPurchaseTypeGroupcode.Text = My_DataRow["Code"].ToString();
            txtPurchaseTypeGroup.Text = My_DataRow["Description"].ToString();
            hdfTCDCode.Value = My_DataRow["TCDCode"].ToString();
            hdfTCDID.Value = My_DataRow["TCDID"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceToSupplier);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
            }

        }


        protected void btnAccountEffect_Click(object sender, EventArgs e)//20/11/2017 Vivek
        {
            try
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtInvoiceNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierOrderInvoice_Reversal);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;
                DataTable table;
                table = SQL_MyDataSet_Detail_Information.Tables[0];
                object sumObject, sumObject1;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 2).ToString();
                txtgrdTotalDebitAmount.Text = Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 2).ToString();


                grdAccountEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }



        private void Get_Document_Amount(int varSupplierOrderInvoiceID, int varReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                decimal varAmount = new WS_DentaSoft.WS_Finance().Get_document_amount(
                                  ((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice),
                                   Convert.ToInt32(ViewState["SupplierOrderInvoiceID"].ToString() == "" ? "0" : ViewState["SupplierOrderInvoiceID"].ToString()),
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
        protected void ImgBalanceAmount_Click(object sender, ImageClickEventArgs e)
        {
            try
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PP_Check_Invoice_Reference(0, ((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), txtInvoiceNumber.Text.Trim());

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

        protected void dtpInvoiceDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpInvoiceDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), Convert.ToInt32(objLogin_Information.LoginUserID), dtpInvoiceDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TSupplierOrderInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }
    }
}
