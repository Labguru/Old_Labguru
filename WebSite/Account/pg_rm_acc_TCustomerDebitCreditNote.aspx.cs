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
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TCustomerDebitCreditNote : System.Web.UI.Page
    {

        #region Varibles_Declaration
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote = 0;
        const byte pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        const string pconst_grdAccountingInformation_Edit = "Edit";
        const string pconst_grdAccountingInformation_Delete = "Delete";
        const string pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID = "CustomerDebitCreditNoteDetailID";
        const string pconst_grdAccountingInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAccountingInformation_CustomerDebitCreditNoteID = "CustomerDebitCreditNoteID";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountingInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountingInformation_AllowOtherCurrency = "AllowOtherCurrency";
        const string pconst_grdAccountingInformation_Amount = "Amount#";
        const string pconst_grdAccountingInformation_CostCenter = "CostCenter";
        const string pconst_grdAccountingInformation_TotalAmount = "Amount";
        const string pconst_grdAccountingInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID#";
        const string pconst_grdAccountingInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdAccountingInformation_RefDocID = "RefDocID";
        const string pconst_grdAccountingInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdAccountingInformation_RefDocNo = "RefDocNo#";
        const string pconst_grdAccountingInformation_RefDocDate = "RefDocDate";
        const string pconst_grdAccountingInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdAccountingInformation_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdAccountingInformation_Remark = "Remark";
        const string pconst_grdAccountingInformation_Remark1 = "Remark1";
        const string pconst_grdAccountingInformation_Createdby = "Createdby";
        const string pconst_grdAccountingInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountingInformation_ModificationDate = "ModificationDate";

        const string pconst_grdAccountingInformation_ItemBaseORNot = "ItemBaseORNot";
        const string pconst_grdAccountingInformation_GSTAmount = "GSTAmount";
        const string pconst_grdAccountingInformation_CGSTRate = "CGSTRate";
        const string pconst_grdAccountingInformation_CGSTAmount = "CGSTAmount";
        const string pconst_grdAccountingInformation_SGSTRate = "SGSTRate";
        const string pconst_grdAccountingInformation_SGSTAmount = "SGSTAmount";
        const string pconst_grdAccountingInformation_IGSTRate = "IGSTRate";
        const string pconst_grdAccountingInformation_IGSTAmount = "IGSTAmount";
        const string pconst_grdAccountingInformation_CGSTSaleTypeID = "CGSTSaleTypeID";
        const string pconst_grdAccountingInformation_CGSTSaleTypeTCDID = "CGSTSaleTypeTCDID";
        const string pconst_grdAccountingInformation_SGSTSaleTypeID = "SGSTSaleTypeID";
        const string pconst_grdAccountingInformation_SGSTSaleTypeTCDID = "SGSTSaleTypeTCDID";
        const string pconst_grdAccountingInformation_IGSTSaleTypeID = "IGSTSaleTypeID";
        const string pconst_grdAccountingInformation_IGSTSaleTypeTCDID = "IGSTSaleTypeTCDID";
        



        const string pconst_grdAccountingInformation_TCDAmount = "TCDAmount";

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";


        const int pconst_grdAccountingInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountingInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountingInformation_ColIndex_CustomerDebitCreditNoteDetailID = 2;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdAccountingInformation_ColIndex_CustomerDebitCreditNoteID = 4;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountID = 5;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountCode = 6;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccount = 7;
        const int pconst_grdAccountingInformation_ColIndex_AllowOtherCurrency = 8;
        const int pconst_grdAccountingInformation_ColIndex_Amount = 9;
        const int pconst_grdAccountingInformation_ColIndex_CostCenter = 10;
        const int pconst_grdAccountingInformation_ColIndex_RefDocSoftwareSubComponentID = 11;
        const int pconst_grdAccountingInformation_ColIndex_RefDocSoftwareSubComponent = 12;
        const int pconst_grdAccountingInformation_ColIndex_RefDocID = 13;
        const int pconst_grdAccountingInformation_ColIndex_RefDocReferenceID = 14;
        const int pconst_grdAccountingInformation_ColIndex_RefDocNo = 15;
        const int pconst_grdAccountingInformation_ColIndex_RefDocDate = 16;
        const int pconst_grdAccountingInformation_ColIndex_RefDocAmount = 17;
        const int pconst_grdAccountingInformation_ColIndex_RefDocBalanceAmount = 18;
        const int pconst_grdAccountingInformation_ColIndex_Remark = 19;
        const int pconst_grdAccountingInformation_ColIndex_Remark1 = 20;
        const int pconst_grdAccountingInformation_ColIndex_Createdby = 21;
        const int pconst_grdAccountingInformation_ColIndex_CreationDate = 22;
        const int pconst_grdAccountingInformation_ColIndex_ModifyBy = 23;
        const int pconst_grdAccountingInformation_ColIndex_ModificationDate = 24;
        const int pconst_grdAccountingInformation_ColIndex_ItemBaseORNot = 25;
        const int pconst_grdAccountingInformation_ColIndex_GSTAmount = 26;
        const int pconst_grdAccountingInformation_ColIndex_CGSTRate =27;
        const int pconst_grdAccountingInformation_ColIndex_CGSTAmount = 28;
        const int pconst_grdAccountingInformation_ColIndex_SGSTRate =29;
        const int pconst_grdAccountingInformation_ColIndex_SGSTAmount = 30;
        const int pconst_grdAccountingInformation_ColIndex_IGSTRate = 31;
        const int pconst_grdAccountingInformation_ColIndex_IGSTAmount =32;
        const int pconst_grdAccountingInformation_ColIndex_CGSTSaleTypeID = 34;
        const int pconst_grdAccountingInformation_ColIndex_CGSTSaleTypeTCDID = 35;
        const int pconst_grdAccountingInformation_ColIndex_SGSTSaleTypeID = 36;
        const int pconst_grdAccountingInformation_ColIndex_SGSTSaleTypeTCDID =37;
        const int pconst_grdAccountingInformation_ColIndex_IGSTSaleTypeID = 38;
        const int pconst_grdAccountingInformation_ColIndex_IGSTSaleTypeTCDID = 39;

        WS_DentaSoft.WS_Admin objWS_Admin;



        //For TCD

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
        //For TCD
        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationunit.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationUnitDetail.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNoteType.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvNoteNumber.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNoteDate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCustomerCodeDetail.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSalesPerson.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();
                rqfvSalesPersonDetail.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();
                rqfvPayTerm.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvCurrencyDetail.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvBasicAmount.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                // rqfvReversalRemark.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCustomerNameDetail.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvCustomerTypeDetail.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvcmbReferencedocumenttype.ErrorMessage = (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                ////$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute(short varSSCF)
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote) + ",'" + ViewState["CustomerDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote) + ",'" + ViewState["CustomerDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote) + ",'" + ViewState["CustomerDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #endregion


        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] == null ? null : (ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] == null ? null : (ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, false);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //  BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));


                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                throw ex;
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
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["CustomerDebitCreditNoteID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationunitcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNoteType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerCreditDebitSoftwareSubComponentID"].ToString();
                cmbNumberingType.Items.Clear();
                Set_Combo_Value_OnTextChange();
                //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);
                cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                //if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                //{
                //    //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, true, true);
                //    if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //    }
                //    else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //    }
                //}
                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //    Set_Numbering_System_ViewState();
                //}
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //                txtNumberingDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);


                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();

                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerName"].ToString();
                    //txtCustomerCode.Text = "";
                }
                else
                {
                    hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                    txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                    txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                }
                //statusChanged();
                SetCustomerControl();
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                ViewState["CustomerID"] = hdfCustomerID.Value;
                ViewState["CustomerCode"] = txtCustomerCode.Text;
                ViewState["Customer"] = txtCustomerDescription.Text;
                ViewState["CustomerName"] = txtCustomerName.Text;
                ViewState["RecordToBeDeleted"] = false;

                txtNoteNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                //<<rupesh

                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                //Set_Calendar_Property(dtpNoteDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtBasicAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                hdfPurposeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeID"].ToString();
                txtPurposeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeCode"].ToString();
                txtPurposeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineType"].ToString();

                hdfCustomerNoteTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeID"].ToString();
                txtCustomerNoteTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeCode"].ToString();
                txtCustomerNoteTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineType"].ToString();

                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();
                txtGSTAmount.Text= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["GSTAmount"].ToString();
                txtCustomerNoteNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteNumber"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"] == DBNull.Value)
                {
                    dtpCustomerNoteDate.SelectedDate = null;
                }
                else
                {
                    dtpCustomerNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"]);
                    //Set_Calendar_Property(dtpCustomerNoteDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"]));

                }


                hdfSaleTypeGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SaleTypeGroupID"].ToString();
                txtSaleTypeGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SaleTypeGroupCode"].ToString();
                txtSaleTypeGroupDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SaleTypeGroup"].ToString();


                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();

                ViewState["SalesPersonCode"] = txtSalesPersonCode.Text;

                hdfPaytermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPaytermCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayterm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                //currencyChange();
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                chkAutoAdjust.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AutoAdjust"].ToString());
                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0);
                //Grid New Code

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 0).ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));

                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count.ToString());

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    txtCustomerCode.Enabled = false;
                    imgbtnCustomerCode.Enabled = false;
                    txtSaleTypeGroupCode.Enabled = false;
                    imgbtnSaleTypeGroupCode.Enabled = false;
                }
                else
                {
                    txtCustomerCode.Enabled = true;
                    imgbtnCustomerCode.Enabled = true;
                    txtSaleTypeGroupCode.Enabled = true;
                    imgbtnSaleTypeGroupCode.Enabled = true;
                }
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                ActivateRelatedButtons();
                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = false;
                cmbNoteType.Enabled = false;
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                Set_Operation_Button();

                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenterDetailDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet);
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (txtAdjustmentAmount.Text != "" && txtAdjustmentAmount.Text != null)
                {
                    if (double.Parse(txtAdjustmentAmount.Text) > 0) //Adjustment Amount validation add by rupesh
                    {
                      
                        if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                            Convert.ToDateTime(dtpNoteDate.SelectedDate),
                            2,
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                            ) == false)
                        {
                            ajxmngr.Alert("Geleral Ledger Account Not Exists For Adjustment Amount");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
              }


                //System Round off Checking
                if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                    Convert.ToDateTime(dtpNoteDate.SelectedDate),
                    7,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert("Geleral Ledger Account Not Exists For System Adjustment Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpNoteDate.SelectedDate),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == false)
                {
                    ajxmngr.Alert("Customer Account is not available");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToDateTime(dtpNoteDate.SelectedDate),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == false)
                {
                    ajxmngr.Alert("Customer Account is not available");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToInt32(ViewState["ItemBaseORNot"].ToString()) != 12140 && Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value) == 0)
                {
                    ajxmngr.Alert("Please Provide SaleType Group Code...");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountingInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0], pconst_grdAccountingInformation_GeneralLedgerAccountCode, pconst_grdAccountingInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAccountingInformation, (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAccountingInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_ColIndex_RefDocSoftwareSubComponentID, pconst_grdAccountingInformation_ColIndex_RefDocID, pconst_grdAccountingInformation_ColIndex_RefDocReferenceID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())) > objLogin_Information.LoginFinYearEndingDate)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((dtpCustomerNoteDate.SelectedDate != null))
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString())) < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())))
                    {
                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerNoteDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                //}
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = SQL_MyDataSet_MultiLanguage_Information;


                //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value),
                //               Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                //              Convert.ToDateTime(dtpNoteDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                //             Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToInt32(ViewState["ItemBaseORNot"].ToString()) == 12139)
                //{
                //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtSaleTypeGroupCode.Text);
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet);
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.GateEntry_Purchase_Order)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = SQL_MyDataSet_MultiLanguage_Information;

                //}
                //if (Convert.ToInt16(cmbStatus.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Common_Status.Reverse))
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet);
                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = SQL_MyDataSet_MultiLanguage_Information;

                //}
                if (Convert.ToDecimal(txtBasicAmount.Text == "" ? "0" : txtBasicAmount.Text) == 0)
                {
                    ajxmngr.Alert("Please Provide Basic Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                double varTotalAmount = 0;
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    if ((Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_Delete])) == false)
                    {
                        if ((((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountCode"]).ToString()) == "" && Convert.ToInt32(ViewState["ItemBaseORNot"].ToString()) == 12140)
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if ((((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]).ToString()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    varTotalAmount = Math.Round(varTotalAmount + Convert.ToDouble((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TotalAmount]), 0);
                    if (varTotalAmount != Convert.ToDouble(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDebitBaseamount.Text.Trim())))
                    {
                        ajxmngr.Alert("Debit amount and Credit amount Should Be Same");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                // header part cost center validation
                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] == null)
                {
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);

                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] != null)
                {
                    if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Tables.Contains("-1".ToString()) == true)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Tables["-1".ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                //>>>>>>>

                // detail part cost center validation
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                    {
                        int varCustomerDebitCreditNoteDetailID;
                        decimal varAmount;
                        varCustomerDebitCreditNoteDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1)]);

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetailDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteDetailID, false);

                            if (SQL_MyDataSet_CostCenterDetailDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetailDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //Authorize and save and authorize
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                //{
                //For Customer Deactivate
                byte varReturnValue = 0;
                varReturnValue = objWS_Common.Saving_Validation_For_Customer
                    (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote,
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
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
                }


                // Validation For Sales Person
                if (Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value) != 0)
                {
                    varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(objLogin_Information.LoginWarehouseID), 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }


                //For Deactivate and Ref Doc No Validation

                //Convert.ToInt16((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"])
                //Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocID"])
                //Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"])


                //For Deactivate and Ref Doc No Validation
                varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNote_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfPaytermID.Value == "" ? "0" : hdfPaytermID.Value), Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value), Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbCustomerType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"].ToString()), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                        {
                            if ((hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                            }
                            else if (txtCustomerName.Text.Trim() != "")
                            {
                                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                        {
                            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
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

                }

                //double varTotalAmount = 0;
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false && (bool)ViewState["ScreenInEditMode"] == false)
                    {
                        varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNote_SavingValidations_Detail(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                            Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            Convert.ToInt16((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]),
                            Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocID"]),
                            Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountID"]), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_General_Ledger_Account]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            //Expense Type /inmcome type error plus Ref doc check function error error
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                                {
                                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        //For Amount Validation Not Less than Ref Doc
                        if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
                            if ((((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocNo"]).ToString()) != "")
                                if ((((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]) != DBNull.Value) && (((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocBalanceAmount"]) != DBNull.Value))
                                {
                                    if (Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]) > Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocBalanceAmount"]))
                                    {
                                        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                        //varTotalAmount = varTotalAmount + Convert.ToDouble((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TotalAmount]);
                    }
                }

                //if (varTotalAmount != Convert.ToDouble(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text.Trim())))
                //{
                //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false &&
                           //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                           Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                           BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)

                            ) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }
                // }

                //Authorize and save and authorize
                ////<<<<*>>>><<<*>>>?\\\\REVERSAL
                /* Reversal Validation */
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"];


                //    if (dtpReversalDate.SelectedDate == null)
                //    {
                //        ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    //if (Convert.ToDateTime(dtpReversalDate.SelectedDate == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpReversalDate.SelectedDate))).Date < Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"] == DBNull.Value ? objLogin_Information.ServerDate.Date : Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).Date)
                //    //{
                //    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    //}


                //    byte varReturnValue = 0;
                //    for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                //    {

                //        varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNote_SavingValidations_Detail(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                //            Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                //            Convert.ToInt16((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]),
                //        Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocID"]),
                //        Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountID"]), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //        switch (varReturnValue)
                //        {
                //            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                //                {
                //                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //        }

                //    }

                //}
                ////<<<<*>>>><<<*>>>?\\\\REVERSAL
                if (Convert.ToInt32(ViewState["ItemBaseORNot"].ToString()) != 12140 && new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpNoteDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value),
                          objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                           Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)))
                {
                    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtSaleTypeGroupCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteID"] = ViewState["CustomerDebitCreditNoteID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationunitcode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerCreditDebitSoftwareSubComponentID"] = Convert.ToInt16(cmbNoteType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtNoteNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeID"] = hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeCode"] = txtPurposeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineType"] = txtPurposeDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeID"] = hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineTypeCode"] = txtCustomerNoteTypeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteTypeUserDefineType"] = txtCustomerNoteTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AutoAdjust"] = chkAutoAdjust.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteNumber"] = txtCustomerNoteNumber.Text;
                //\\
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SaleTypeGroupID"] = hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SaleTypeGroupCode"] = txtSaleTypeGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SaleTypeGroup"] = txtSaleTypeGroupDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["GSTAmount"] = txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();
                //\\
                if (dtpCustomerNoteDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerNoteDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerID"] = (hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomerName.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermID"] = hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPaytermCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayterm.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Amount"] = txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Remark"] = txtParticulars.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                Sql_MyDataSet.AcceptChanges();
                ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varCustomerDebitCreditNoteID, int varReferenceID, bool varFromPageLoad, byte varSituationID, DataSet varDetailDataset)
        {
            try
            {
                if (Search_Detail_Information(varCustomerDebitCreditNoteID, varReferenceID, varFromPageLoad, varSituationID, varDetailDataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["ItemBaseORNot"] = "0";
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountingInformation);

                    grdAccountingInformation.DataSource = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"];
                    grdAccountingInformation.DataBind();
                    if ((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Count != 0)
                    {
                        ViewState["ReferenceDocumentID"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["RefDocID"].ToString();
                        ViewState["ReferenceDocumentRefID"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                        ViewState["ItemBaseORNot"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["ItemBaseORNot"].ToString();
                        txtCreditbaseamount.Text = Math.Round(Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["Amount"].ToString() == "" ? "0" : (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["Amount"].ToString()), 0).ToString();

                        string varRefDocSoftwareSubComponentID = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();

                        if (varRefDocSoftwareSubComponentID != "" && Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["Edit"].ToString()) == true)
                        {
                            cmbReferencedocumenttype.SelectedValue = varRefDocSoftwareSubComponentID;
                            GridColumnChange();
                        }
                    }

                    if (Convert.ToInt32(ViewState["ItemBaseORNot"].ToString() == "" ? "0" : ViewState["ItemBaseORNot"].ToString()) == 12139)
                    {
                        lblSaleTypeGroupCode.Font.Bold = true;
                        txtSaleTypeGroupCode.Enabled = true;
                        txtSaleTypeGroupDescription.Enabled = true;
                        hdfSaleTypeGroupID.Value = hdfSaleTypeGroupID.Value;
                        txtSaleTypeGroupCode.Text = txtSaleTypeGroupCode.Text;
                        txtSaleTypeGroupDescription.Text = txtSaleTypeGroupDescription.Text;
                    }
                    else if (Convert.ToInt32(ViewState["ItemBaseORNot"].ToString() == "" ? "0" : ViewState["ItemBaseORNot"].ToString()) == 12140)
                    {
                        lblSaleTypeGroupCode.Font.Bold = false;
                        txtSaleTypeGroupCode.Enabled = false;
                        txtSaleTypeGroupDescription.Enabled = false;
                        hdfSaleTypeGroupID.Value = "";
                        txtSaleTypeGroupCode.Text = "";
                        txtSaleTypeGroupDescription.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varCustomerDebitCreditNoteID, int varReferenceID, bool varFromClearScreen, byte varSituationID, DataSet varDetailDataset
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if (varCustomerDebitCreditNoteID == 0 && varFromClearScreen == true && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountingInformation);
                    ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["RM_ACC_TCustomerDebitCreditNoteDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varCustomerDebitCreditNoteID == 0 && varFromClearScreen == false && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["RM_ACC_TCustomerDebitCreditNoteDetail_Original"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    returnVal = objWS_Account.RM_ACC_TCustomerDebitCreditNote_Search_Detail_Information
                        (
                            Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                            0,
                            varReferenceID,
                            varCustomerDebitCreditNoteID,
                            Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            txtCustomerName.Text.Trim(),
                            Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                            txtRefDocNoForm.Text.Trim(),
                            txtRefDocNoTo.Text.Trim(),
                            Convert.ToDateTime(dtpRefdatefrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdatefrom.SelectedDate.ToString()))),
                            Convert.ToDateTime(dtpRefdateto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdateto.SelectedDate.ToString()))),
                            Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtRefDocBalAmtFrom.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRefDocBalAmtFrom.Text),
                            Convert.ToDecimal(txtRefDocBalAmtTo.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRefDocBalAmtTo.Text),
                            Convert.ToInt32(hdfDefaultAccounID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultAccounID.Value),
                            Convert.ToBoolean(chkAutoAdjust.Checked),
                            varSituationID,
                            varDetailDataset,
                            out SQL_MyDataSet_Detail_Information,
                            out SQL_MyDataAdapter);






                    //(Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                    if ((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    }
                    else
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows.Count; i++)
                        {
                            double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]);
                            double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_IGSTRate]);
                            double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_CGSTRate]);
                            double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_SGSTRate]);

                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_IGSTAmount] = Math.Round((((varAmount - 0) * varIGSTRate) / 100), 2);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_CGSTAmount] = Math.Round((((varAmount - 0) * varSGSTRate) / 100), 2);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_SGSTAmount] = Math.Round((((varAmount - 0) * varCGSTRate) / 100), 2);
                        }
                        ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
                    }
                    /*if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                        {
                            (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        }
                        else
                        {
                            ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                        }
                        ViewState["RM_ACC_TCustomerDebitCreditNoteDetail_Original"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Copy();
                    }*/
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Search_DefaultUDT()

        private void Search_Default_UDT()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfPurposeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtPurposeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtPurposeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfPurposeID.Value = "";
                txtPurposeCode.Text = "";
                txtPurposeDescription.Text = "";
            }

            SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            SQL_MyDataAdapter = null;
            Sql_MyDataSet = null;



            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfCustomerNoteTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtCustomerNoteTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtCustomerNoteTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfCustomerNoteTypeID.Value = "";
                txtCustomerNoteTypeCode.Text = "";
                txtCustomerNoteTypeDescription.Text = "";
            }



        }

        #endregion


        //private void statusChanged()
        //{
        //    if ((bool)ViewState["ScreenInEditMode"] == true)
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            pnlReversalInfo.Enabled = true;
        //            //lblReversalNumber.Font.Bold = false;
        //            lblReversalDate.Font.Bold = true;
        //            //lblReversalRemark.Font.Bold = true;
        //            //rqfvReversalRemark.Enabled = true;
        //            rqfvReversalDate.Enabled = true;
        //            //
        //            //if(Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //            //{
        //            //    Set_MultiLanguage_Attribute((short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier);
        //            //}
        //            //else
        //            //{
        //            //Set_MultiLanguage_Attribute((short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark);
        //            //}

        //        }
        //        else
        //        {
        //            pnlReversalInfo.Enabled = false;
        //            //lblReversalRemark.Font.Bold = false;
        //            lblReversalDate.Font.Bold = false;
        //            //rqfvReversalRemark.Enabled = false;
        //            rqfvReversalDate.Enabled = false;
        //            //
        //        }
        //    }
        //    else
        //    {
        //        pnlReversalInfo.Enabled = true;
        //        //lblReversalRemark.Font.Bold = false;
        //        lblReversalDate.Font.Bold = false;
        //        //rqfvReversalRemark.Enabled = false;
        //        rqfvReversalDate.Enabled = false;
        //        //
        //    }
        //}

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //*** Screen wise changes
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNoteType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingDescription.Text = "";
                //ViewState["StatusID"] = cmbStatus.SelectedValue;
                cmbNumberingType.Enabled = true;
                ViewState["CustomerDebitCreditNoteTCDID"] = 0;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationunitcode.Text = "";
                    txtOrganizationunitdescription.Text = "";
                    txtOrganizationunitcode.ReadOnly = false;
                    imgbtnOrganizationunit.Enabled = true;
                    cmbNumberingType.Items.Clear();
                }
                lblStatusSet.Text = "";
                txtNoteNumber.Text = "";
                dtpNoteDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;

                hdfPurposeID.Value = "";
                txtPurposeCode.Text = "";
                txtPurposeDescription.Text = "";
                hdfCustomerDrCrNoteID.Value = "";

                hdfCustomerNoteTypeID.Value = "";
                txtCustomerNoteTypeCode.Text = "";
                txtCustomerNoteTypeDescription.Text = "";

                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";

                //cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                hdfSaleTypeGroupID.Value = "";
                txtSaleTypeGroupCode.Text = "";
                txtSaleTypeGroupDescription.Text = "";

                txtCustomerName.Text = "";

                txtCustomerNoteNumber.Text = "";
                dtpCustomerNoteDate.SelectedDate = null;

                hdfPaytermID.Value = "";
                txtPaytermCode.Text = "";
                txtPayterm.Text = "";

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";

                chkAutoAdjust.Checked = false;

                txtParticulars.Text = "";
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtGrossAmount.Text = "";
                txtNetAmount.Text = "";
                txtGSTAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtNetAmount.Text = "";
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                //Grid New Code
                ViewState["CustomerDebitCreditNoteID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["RecordToBeDeleted"] = false;
                ViewState["CustomerType"] = 0;
                ViewState["CustomerID"] = 0;
                ViewState["CustomerCode"] = "";
                ViewState["Customer"] = "";
                ViewState["CustomerName"] = "";
                ViewState["SalesPersonCode"] = "";
                ViewState["RecordToBeDeleted"] = false;
                ViewState["Remember_OU"] = "";
                ViewState["Currency"] = "";
                //(ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Clear();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0);
                txtBasicAmount.Text = "";

                //Set_Calendar_Property(dtpNoteDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpCustomerNoteDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpRefdatefrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpRefdateto, objLogin_Information.ServerDate);


                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                cmbReferencedocumenttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                Set_Numbering_System_ViewState();

                cmbNumberingType.Enabled = true;
                cmbNoteType.Enabled = true;

                txtRefDocBalAmtFrom.Text = "";
                hdfRefDocFromReferenceID.Value = "";
                txtRefDocBalAmtTo.Text = "";
                hdfRefDocNoToReferenceID.Value = "";
                hdfRefDocNoFromID.Value = "";
                hdfRefDocNoToID.Value = "";
                txtRefDocNoForm.Text = "";
                txtRefDocNoTo.Text = "";
                dtpRefdatefrom.SelectedDate = null;
                dtpRefdateto.SelectedDate = null;
                txtDefaultAccount.Text = "";
                txtExchangeRate.Enabled = true;
                hdfAllowOtherCurrency.Value = "";
                hdfDefaultAccounID.Value = "";
                txtDefaultAccountDescription.Text = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                //statusChanged();
                ActivateRelatedButtons();
                pnlReversalInfo.Enabled = true;
                // lblReversalRemark.Font.Bold = false;
                lblReversalDate.Font.Bold = false;
                //rqfvReversalRemark.Enabled = false;
                //rqfvReversalDate.Enabled = false;

                txtReversalNumber.Text = "";
                txtDebitBaseamount.Text = "";
                txtCreditbaseamount.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                hdfGeneralLedgerAccountID.Value = "";

                txtCustomerCode.Enabled = true;
                imgbtnCustomerCode.Enabled = true;
                txtSaleTypeGroupCode.Enabled = true;
                imgbtnSaleTypeGroupCode.Enabled = true;

                Session["RM_ACC_TCustomerDebitCreditNote_DataAdapter"] = null;
                ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                Set_Focus_To_Next_Control(txtOrganizationunitcode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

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

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoteType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.CustomerDebitCreditNote_NoteType, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);

            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);
        }
        protected void Set_Combo_Value_OnTextChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationunitID.Value != "")
            {
                // *************this code is commented as numbering system for this page will not be dependent on note type....

                //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //}
                //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //}

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            }
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
            cmbNoteType.SelectedValue = "12081";
            foreach (RadComboBoxItem item in cmbNoteType.Items)
            {
                if (item.Value == "12072")
                {
                    item.Enabled = false;
                }
            }
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);

            dtpNoteDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpNoteDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            SetCustomerControl();
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationunitcode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();

                }
                else
                {
                    txtNumberingDescription.Text = "";
                    cmbNumberingType.Items.Clear();
                }

            }
            else
            {
                txtOrganizationunitcode.Text = "";
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationunitcode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
            currencyChange();

            Search_Default_UDT();
            if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            {
                chkAutoAdjust.Checked = true;
            }
            else
            {
                chkAutoAdjust.Checked = false;
            }
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtOrganizationunitcode || sender == imgbtnOrganizationunit)
            {
                if (txtOrganizationunitcode.Text == "" && txtOrganizationunitcode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
                else if ((cmbNoteType.SelectedValue == "" || cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && cmbNoteType.Enabled == true)
                {
                    Set_Focus_To_Next_Control(cmbNoteType);
                }
                else if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && cmbNoteType.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                }
                else if (dtpNoteDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                }

                else if (dtpNoteDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }
            else if (sender == txtNoteNumber || sender == imgbtnNoteNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                }
                else if (dtpNoteDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
            }
            //else if (sender == cmbStatus)
            //{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbStatus.SelectedValue == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Common_Status.Reverse)))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
            //    }
            //    else if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
            //    }
            //    else if (dtpNoteDate.SelectedDate.ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
            //    }
            //    else if (dtpEntryDate.SelectedDate.ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

            //    }
            //    else
            //    {
            //        Set_Focus_To_Next_Control(cmbCustomerType);
            //    }
            //}
            else if (sender == dtpNoteDate)
            {
                if (dtpNoteDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
                else if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate.ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);

                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }
            else if (sender == cmbNoteType)
            {
                if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingType);
                }

            }
            else if (sender == cmbCustomerType)
            {
                if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Enabled && txtCustomerCode.ReadOnly == false)
                {
                    Set_Focus_To_Next_Control(txtCustomerCode);
                }
                else if (txtCustomerName.Enabled && txtCustomerName.ReadOnly == false)
                {
                    Set_Focus_To_Next_Control(txtCustomerName);
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomerCode)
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
            else if (sender == txtCustomerName || sender == imgbtnCustomerName)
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
            else if (sender == txtCustomerNoteTypeCode || sender == imgbtnCustomerNoteTypeCode)
            {
                if (txtCustomerNoteTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesPersonCode);
                }
            }
            else if (sender == txtPurposeCode || sender == imgbtnPurposeCode)
            {
                if (txtPurposeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtPayterm);
                }
            }
            else if (sender == txtPaytermCode || sender == imgbtnPayterm)
            {
                if (txtPaytermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbPayMode);
                }
            }

            else if (sender == txtSalesPersonCode || sender == imgbtnSalesPerson)
            {
                if (txtSalesPersonCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbPayMode);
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
                    if (txtExchangeRate.ReadOnly == false && txtExchangeRate.Enabled == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    }
                    else if (txtBasicAmount.Text.Trim() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                    }
                    else if (chkAutoAdjust.Checked == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                    }
                    else
                    {
                        Set_Focus_To_Next_Control(cmbReferencedocumenttype);
                    }
                }
            }

            else if (sender == cmbReferencedocumenttype)
            {
                if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtRefDocNoForm);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
            }
            else if (sender == txtRefDocNoForm)
            {
                if (txtRefDocNoForm.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtRefDocNoTo);
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
            }
            else if (sender == txtRefDocNoTo)
            {
                if (txtRefDocNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDefaultAccount);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                }
            }
            else if (sender == dtpRefdatefrom)
            {
                if (dtpRefdatefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                }
                else
                {
                    Set_Focus_To_Next_Control(dtpRefdateto);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                }
            }
            else if (sender == dtpRefdateto)
            {
                if (dtpRefdateto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdateto);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDefaultAccount);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                }
            }
            else if (sender == txtDefaultAccount)
            {
                if (txtDefaultAccount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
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


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtNoteNumber, txtNoteNumber.ID, imgbtnNoteNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode, txtOrganizationunitcode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode, txtPurposeCode.ID, imgbtnPurposeCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtCustomerNoteTypeCode, txtCustomerNoteTypeCode.ID, imgbtnCustomerNoteTypeCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType);
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPaytermCode, txtPaytermCode.ID, imgbtnPayterm.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPaytermCode, txtPaytermCode.ID, imgbtnPayterm.ID, "", 0, "");

            //   BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtDefaultAccount, txtDefaultAccount.ID, imgbtnDefaultAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtDefaultAccount, txtDefaultAccount.ID, imgbtnDefaultAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.Ten, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_DebitCreditNote_Reversal);
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPerson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPerson.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingDescription, txtNumberingDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSaleTypeGroupCode, txtSaleTypeGroupCode.ID, imgbtnSaleTypeGroupCode.ID, "", 0, "");//Vivek
        }

        protected void imgbtnNoteNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtNoteNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtNoteNumber.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfCustomerDrCrNoteID.Value = My_DataRow["ID"].ToString();
                txtNoteNumber.Text = My_DataRow["TransactionNumber"].ToString();
                dtpNoteDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
            }
        }
        protected void imgbtnOrganizationunit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationunitcode_TextChanged(sender, e);
        }
        protected void imgbtnPurposeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurposeCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesPerson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesPersonCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerNoteTypeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerNoteTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }
        protected void imgbtnPayterm_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPaytermCode_TextChanged(sender, e);
        }
        protected void imgbtnRefDocNoForm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoForm_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNoTo_TextChanged(sender, e);
        }
        protected void imgbtnDefaultAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDefaultAccount_TextChanged(sender, e);
        }
        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
        }
        protected void imgbtnSaleTypeGroupCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleTypeGroupCode_TextChanged(sender, e);
        }
        protected void txtSaleTypeGroupCode_TextChanged(object sender, EventArgs e)//Vivek
        {
            if (txtCustomerCode.Text != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSaleTypeGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeGroupCode.ID, out My_DataRow, 0);

                hdfSaleTypeGroupID.Value = My_DataRow["ID"].ToString();
                txtSaleTypeGroupCode.Text = My_DataRow["Code"].ToString();
                txtSaleTypeGroupDescription.Text = My_DataRow["Description"].ToString();

                if (txtSaleTypeGroupCode.Text == "")
                {
                    ViewState["ImageButtonClicked"] = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
            }
            else
            {
                txtSaleTypeGroupCode.Text = "";
                txtSaleTypeGroupDescription.Text = "";
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);

                if (txtRefDocNoForm.Text != "")
                {
                    if (Convert.ToBoolean(ViewState["RecordToBeDeleted"]) == true)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] == null ? null : (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet));
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] == null ? null : (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet));
                    }
                    int varReferencedocumenttype = Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), true, varReferencedocumenttype);

                    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
                    {
                        (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
                    }
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                else
                {
                    ajxmngr.Alert("Please Provide Invoice No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote + "," + 0 + ")");


                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtNoteNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "CUSTOMER DEBIT CREDIT NOTE DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.CustomerDebitCreditNote;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerDebitCreditNote);

                    Fill_Combo();

                    Set_Validator_Error_Message();

                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["RecordWise_Max_AmendmentNo"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["CustomerType"] = "";
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerID"] = 0;
                    ViewState["CustomerCode"] = "";
                    ViewState["SalesPersonCode"] = "";
                    ViewState["Customer"] = "";
                    ViewState["CustomerName"] = "";
                    ViewState["CustomerDebitCreditNoteID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["Remember_OU"] = "";
                    ViewState["Currency"] = "";
                    ViewState["CustomerDebitCreditNoteTCDID"] = 0;
                    Set_Default_Value_In_Controls();
                    Set_Combo_Value_OnTextChange();
                    //statusChanged();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, null);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = false;
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);

                    Search_Default_UDT();
                    //if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //{
                    //    ViewState["AutomaticNumberingSystem"] = true;
                    //    rqfvNoteNumber.Enabled = false;

                    //}
                    //else
                    //{
                    //    ViewState["AutomaticNumberingSystem"] = false;
                    //    rqfvNoteNumber.Enabled = true;

                    //}

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtNoteNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    dtpNoteDate_SelectedDateChanged(null, null);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, out int varCustomerDebitCreditNoteID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varTransactionnumberout = "";
            varCustomerDebitCreditNoteID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_General = new WS_DentaSoft.WS_General();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNote_Insert(
                            Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                            //objLogin_Information.LoginCompanyFinYearReferenceID,
                            //Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            1,
                            Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtNoteNumber.Text.Trim(),
                            Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                            Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value),
                            chkAutoAdjust.Checked,
                            Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            txtCustomerName.Text.Trim(),
                            txtCustomerNoteNumber.Text.Trim(),
                            Convert.ToDateTime(dtpCustomerNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                            Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text)),
                            txtParticulars.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value),
                            (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet),
                            ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Copy()),
                            out varTransactionnumberout, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                        Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text)
                                        );

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["CustomerDebitCreditNoteNo"] = varTransactionnumberout;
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
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                    }
                }

            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record
        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNote_Update(
                        Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]),
                        Convert.ToInt32(ViewState["ReferenceID"]),
                        1,
                        Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                        txtNoteNumber.Text.Trim(),
                        Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                        Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value),
                        chkAutoAdjust.Checked,
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text.Trim(),
                        txtCustomerNoteNumber.Text,
                        Convert.ToDateTime(dtpCustomerNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text),
                        Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text)),
                        txtParticulars.Text.Trim(),
                        (bool)ViewState["AutomaticNumberingSystem"], Convert.ToBoolean(ViewState["RecordToBeDeleted"]), varFromAuthorized, Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value),
                        (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet),
                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet).Copy()), (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                        Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        //Set_Control_Value_From_DataSet((Session["PM_ACC_TSupplierOrderInvoice_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();


                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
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
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        //#region Authorize_Record

        //protected void Authorize_Record()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
        //    }
        //}

        //#endregion

        //#region Reverse_Record

        //protected void Reverse_Record()
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    /////*******************Ol;d Code********************************
        //    //varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierOrderInvoice_Reversal, 0, Convert.ToInt32(ViewState["SupplierOrderInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpReversalDate.SelectedDate))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet)));
        //    //if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, false, 0, null) == 0)
        //    //{
        //    //    BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse));
        //    //    BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse));

        //    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully]["Description"].ToString();
        //    //    ViewState["StatusID"] = cmbStatus.SelectedValue;
        //    //}
        //    //else
        //    //{
        //    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //    //}
        //    /////*******************Ol;d Code********************************

        //    //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
        //    //{
        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_DebitCreditNote_Reversal, 0, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet)));
        //    //}
        //    //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
        //    //{
        //    //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_acc_tcustomerdebitcreditnote_Debit_reversal, 0, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,false, dtpReversalDate.SelectedDate))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] as DataSet)));
        //    //}

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    //else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    //{
        //    //    ajxmngr.Alert(lblInvoiceNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //    //}
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //    }

        //}

        //#endregion

        //#region Hold_Record

        //protected void Hold_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldFailed)]["Description"].ToString());

        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        //#endregion

        //#region Release_Record

        //protected void Release_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        //#endregion


        //#region Cancel_Record

        //protected void Cancel_Record()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        Set_Operation_Button();
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //    }
        //}

        //#endregion

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, 0, 0, txtReversalNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Ten);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfCustomerDrCrNoteID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                txtNoteNumber.Text = "";
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                btnCalculate_Click(null, null);
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                        //btnCalculate_Click(null, null);

                        int varCustomerDebitCreditNoteID = 0;
                        int varError_Number = 0;

                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        // {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true);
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
                            varError_Number = Insert_Record(true, out varCustomerDebitCreditNoteID);
                        }
                        //}
                        //break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        //    {
                        //        Authorize_Record();
                        //    }
                        //    break;

                        //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                        //    {
                        //        Reverse_Record();
                        //    }
                        //    break;

                        //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        //    {
                        //        Cancel_Record();
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Hold:
                        //    {
                        //        Hold_Record(sender);
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Release:
                        //    {
                        //        Release_Record(sender);
                        //    }
                        //    break;
                        //}
                    }
                }
            }
        }

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        btnCalculate_Click(null, null);
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            int varError_Number = 0;
        //            int varCustomerDebitCreditNoteID = 0;
        //            //btnCalculate_Click(null, null);
        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(true);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                        }
        //                    }
        //                    else
        //                    {
        //                        varError_Number = Insert_Record(true, out varCustomerDebitCreditNoteID);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                        }
        //                    }
        //                    break;
        //            }
        //        }
        //    }
        //}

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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.RM_ACC_TCustomerDebitCreditNote_Search(
                        Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID),
                        //Convert.ToInt32(hdfCustomerDrCrNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerDrCrNoteID.Value),
                        0,
                        //objLogin_Information.LoginCompanyFinYearReferenceID,
                        0,
                        0, 0,
                        txtNoteNumber.Text.Trim(),
                        objLogin_Information.NullDate,
                        "",
                        objLogin_Information.NullDate,
                        txtReversalNumber.Text.Trim(),
                        objLogin_Information.NullDate,
                        0,
                        0,
                        0,
                        0,
                        0,
                        "",
                        "",
                        objLogin_Information.NullDate,
                        0,
                        0,
                        "",
                        "", 0,
                        out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.RM_ACC_TCustomerDebitCreditNote_Search(
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                        0,
                        0,
                        Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtNoteNumber.Text.Trim(),
                        Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        txtReversalNumber.Text.Trim(),
                        Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                        Convert.ToInt32(hdfCustomerNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerNoteTypeID.Value),
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text.Trim(),
                        txtCustomerNoteNumber.Text.Trim(),
                        Convert.ToDateTime(dtpCustomerNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpCustomerNoteDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        txtParticulars.Text.Trim(), txtReversalRemark.Text.Trim(), 0, out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TCustomerDebitCreditNote_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
                objLogin_Information = null;
            }

        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TCustomer_Debit_Credit_Note.rpt"));
            if (objWS_Report.Customer_Debit_Credit_Note(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }



        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TCustomerDebitCreditNote_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                    {
                        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                        txtExchangeRate.Enabled = false;
                    }
                    else
                    {
                        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                        txtExchangeRate.Enabled = true;
                    }
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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

                Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                    Set_Control_Value_From_DataSet((ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            }
        }

        protected void grdAccountingInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountingInformation, (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail], pconst_grdAccountingInformation_Edit, pconst_grdAccountingInformation_Delete, i);
                    //(grdAccountingInformation.Items[pconst_grdAccountingInformation_ColIndex_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(BL_Common.Common.Enum_DebitCredit.Debit);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAccountingInformation,
                   pconst_grdAccountingInformation_Amount,
                   pconst_grdAccountingInformation_RefDocDate,
                   pconst_grdAccountingInformation_RefDocAmount,
                   pconst_grdAccountingInformation_RefDocBalanceAmount,
                   pconst_grdAccountingInformation_CreationDate,
                   pconst_grdAccountingInformation_ModificationDate);
        }

        //Grid New Code
        protected void grdAccountingInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountingInformation.DataSource = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAccountingInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_TabIndex(grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                // grid js code
                //e.Item.Attributes.Add("onkeydown", "InsertAndCancel(" + e.Item.ItemIndex + ", " + grdAccountingInformation.Items.Count + ")");
                // 

                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                #region COMMENTED AS REF DOC NUMBER IS DEPENDENT ON SALE PERSON
                // COMMENTED AS REF DOC NUMBER IS DEPENDENT ON SALE PERSON AND REF DOC QUICK SEARCH HAS NO SALE PERSON IN IT. 
                // SO WE ARE MAKING REF DOC RELATED INFO READ ONLY.. 


                //if ((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == "")
                //{
                //    (item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                //    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //}
                //else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                //    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //}
                //else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                //    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //}

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdAccountingInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
                }

                #endregion

                //Nikhil
                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //if (((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString());
                //}

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
                {
                    ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).ReadOnly = true;

                    ((e.Item as GridEditableItem)["CGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)["CGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)["SGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)["SGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)["IGSTRate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)["IGSTAmount"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }


                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && hdfDefaultAccounID.Value != "")
                {
                    (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = hdfDefaultAccounID.Value;
                    (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = txtDefaultAccount.Text.Trim();
                    (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = txtDefaultAccountDescription.Text.Trim();
                    (item[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(hdfAllowOtherCurrency.Value == "" ? "false" : hdfAllowOtherCurrency.Value);
                }

                if (hdfSaleTypeGroupID.Value == "0")
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Enabled = true;
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Enabled = false;
                }

                ViewState["RowIndex"] = grdAccountingInformation.Items.Count;

                //(item[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, item, grdAccountingInformation,
                  pconst_grdAccountingInformation_Amount,
                  pconst_grdAccountingInformation_RefDocDate,
                  pconst_grdAccountingInformation_RefDocAmount,
                  pconst_grdAccountingInformation_RefDocBalanceAmount,
                  pconst_grdAccountingInformation_CreationDate,
                  pconst_grdAccountingInformation_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdAccountingInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }


            
          }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdAccountingInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAccountingInformation_Row"] = e;

                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);
                    //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtRefDocNo_TextChanged);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);

                    //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_CostCenter.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtRefDocNo_TextChanged);
                }
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbRefDocSoftwareSubComponent_SelectedIndexChanged);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdAccountingInformation, pconst_grdAccountingInformation_Amount);
            }
        }

        //Grid New Code
        protected void grdAccountingInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if (Convert.ToInt32(grdAccountingInformation.Items[e.Item.ItemIndex][pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID].Text == "" ? "0" : grdAccountingInformation.Items[e.Item.ItemIndex][pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID].Text) != 0
                    && ((e.CommandName == RadGrid.EditCommandName))
                    )
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed.");
                    return;
                }
            }

            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = null;
                ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail_Original"] as DataSet).Copy();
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
                    // COMMENTED WE WILL NOT ALLOW ADD NEW RECORD AS GRID DATA WILL BE FILTRED ON SALES PERSON... AND THE REF . DOC IN GRID DONT HAVE SALE PERSON IN QUICK SEARCH ...SO USER MUST DO GET DETAIL...


                    //if (hdfOrganizationunitID.Value == "")
                    //{
                    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                    //    e.Canceled = true;
                    //}
                    //else if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
                    //{
                    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                    //    e.Canceled = true;
                    //}
                    //else if (cmbCustomerType.SelectedValue == "" || cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                    //    e.Canceled = true;
                    //}
                    //else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && (txtCustomerName.Text.Trim() == ""))
                    //{
                    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                    //    e.Canceled = true;
                    //}
                    //else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (hdfCustomerID.Value == "" || hdfCustomerID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    //{
                    //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    //    e.Canceled = true;
                    //}

                    //else if (grdAccountingInformation.EditItems.Count != 0 || grdAccountingInformation.MasterTableView.IsItemInserted == true)
                    //{
                    //    e.Canceled = true;
                    //}

                    e.Canceled = true;


                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"];
                ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdAccountingInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varTotalIGSTAmount = 0;
            double varTotalCGSTAmount = 0;
            double varTotalSGSTAmount = 0;

            double varGSTAmount = 0;
            if ((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdAccountingInformation_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdAccountingInformation_TotalAmount]);

                        varTotalIGSTAmount = varTotalIGSTAmount + Convert.ToDouble(row["IGSTAmount"]);
                        varTotalCGSTAmount = varTotalCGSTAmount + Convert.ToDouble(row["CGSTAmount"]);
                        varTotalSGSTAmount = varTotalSGSTAmount + Convert.ToDouble(row["SGSTAmount"]);

                        varGSTAmount = varTotalIGSTAmount + varTotalCGSTAmount + varTotalSGSTAmount;
                    }
                }

            }
            txtGSTAmount.Text = Convert.ToDecimal(varGSTAmount).ToString();
            txtGrossAmount.Text= varTotalAmount.ToString();
            if (e.Column.UniqueName == pconst_grdAccountingInformation_Amount)
            {
                //txtGrossAmount.Text = txtBasicAmount.Text;
                txtNetAmount.Text = (
                                (
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                ) +
                                 (
                                 Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                ).ToString();
                txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 0).ToString();
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                ViewState["TotalAmount"] = varTotalAmount;
            }
            txtCreditbaseamount.Text = Math.Round(Convert.ToDecimal(ViewState["TotalAmount"].ToString() == "" ? "0" : ViewState["TotalAmount"].ToString()), 0).ToString();
        }

        protected void cmbRefDocSoftwareSubComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (Convert.ToInt16((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                }
                //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //}

                //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //}
                //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                //}
                //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note)))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
            }
            else
            {
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox);
            }
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";

        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            //**** Call Reference_QuickSearch ***
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, (sender as TextBox).Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.Twelve);

                (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                else
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = My_DataRow["BalanceAmount"].ToString();

            }
            else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, (sender as TextBox).Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                else
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = My_DataRow["BalanceAmount"].ToString();
            }

            hdfSearchComponent.Value = "";

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text != "")
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox);
            else
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //statusChanged();
            // Set_Focus_To_Next_Control(cmbStatus);
        }
        protected void cmbReferencedocumenttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtRefDocNoForm.Text = "";
            hdfRefDocNoFromID.Value = "";
            hdfRefDocFromReferenceID.Value = "";
            dtpRefdatefrom.SelectedDate = null;

            txtRefDocNoTo.Text = "";
            hdfRefDocNoToID.Value = "";
            hdfRefDocNoToReferenceID.Value = "";
            dtpRefdateto.SelectedDate = null;

            txtRefDocBalAmtFrom.Text = "";
            txtRefDocBalAmtTo.Text = "";


            txtDefaultAccount.Text = "";
            hdfDefaultAccounID.Value = "";

            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            GridColumnChange();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
        }
        public void GridColumnChange()
        {
            if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
            {
                
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTAmount].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTAmount].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTAmount].Visible = true;
            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
            {
               

                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTAmount].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTAmount].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTAmount].Visible = true;
            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue == "" ? "0" : cmbReferencedocumenttype.SelectedValue) == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
            {
             

                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_CGSTAmount].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_SGSTAmount].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTRate].Visible = true;
                grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_IGSTAmount].Visible = true;
            }
            grdAccountingInformation.Rebind();
        }
        private void Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise()
        {

            if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            }
            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }

            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            }
            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)))
            //{
            //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            //}
            //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note)))
            //{
            //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            //}
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count != 0 && hdfCustomerID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }
            else
            {
                SetCustomerControl();
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
            }


        }

        private void SetCustomerControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                //hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                //lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                //txtCustomerBranchCode.Text = "";
                // txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                //txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                imgbtnCustomerName.Enabled = true;
                //imgbtnCustomerBranch.Enabled = false;

                txtCustomerName.ReadOnly = false;
                lblCustomerName.Font.Bold = true;

                rqfvCustomerCodeDetail.Enabled = false;
                rqfvCustomerNameDetail.Enabled = true;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomerName.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //{
                //    Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier));
                //}
                //else
                //{
                //    Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.GateEntry_Purchase_Order));
                //}

            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;
                //lblCustomerBranch.Font.Bold = true;

                txtCustomerCode.ReadOnly = false;
                //txtCustomerBranchCode.ReadOnly = false;
                imgbtnCustomerCode.Enabled = true;
                //imgbtnCustomerBranch.Enabled = true;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;

                rqfvCustomerNameDetail.Enabled = false;

                rqfvCustomerCodeDetail.Enabled = true;
                rqfvCustomerName.Enabled = false;

                rqfvCustomerCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            else
            {
                hdfCustomerID.Value = "";
                // hdfCustomerBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                // txtCustomerBranchCode.Text = "";
                // txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                // txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomerCode.Enabled = false;
                imgbtnCustomerName.Enabled = false;
                // imgbtnCustomerBranch.Enabled = false;
                lblCustomerCode.Font.Bold = false;
                // lblCustomerBranch.Font.Bold = false;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;

                rqfvCustomerCodeDetail.Enabled = false;

                rqfvCustomerNameDetail.Enabled = false;
                rqfvCustomerCode.Enabled = false;

                rqfvCustomerName.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);

            }
        }

        protected void txtBasicAmount_TextChanged(object sender, EventArgs e)
        {
            //txtDebitBaseamount.Text = txtBasicAmount.Text;
            txtGrossAmount.Text = txtBasicAmount.Text;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAutoAdjust);
        }

        protected void txtRefDocNoForm_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            //New Code - Nikhil
            if (hdfOrganizationunitID.Value == "" || hdfOrganizationunitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                return;
            }
            if (cmbCustomerType.SelectedValue == "" || cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                return;
            }
            if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                return;
            }
            if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == "" || hdfCustomerID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }

            //New Code - Nikhil


            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.Eleven);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;
                txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;
                txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtRefDocNoForm.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoForm.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, 0);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;
                txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

            }

            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_SituationID.Eleven);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["Code"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;

            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["Code"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;

            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNoForm.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Eleven, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;

            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false,
                    (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNoForm.Text.Trim(), BL_Common.Common.Enum_SituationID.None, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["Transactionnumber"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;

            }

            ViewState["ImageButtonClicked"] = false;
            if (hdfRefDocNoFromID.Value == "" || hdfRefDocNoFromID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
            else
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);

        }
        protected void txtDefaultAccount_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtDefaultAccount.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultAccount.ID, out My_DataRow, objLogin_Information.LoginCompanyID, txtDefaultAccount.Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtDefaultAccount.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultAccount.ID, out My_DataRow,
           //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate,objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
           BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, txtDefaultAccount.Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Income_Expenditure, false, 0, 0, 0);

            hdfDefaultAccounID.Value = My_DataRow["ID"].ToString();
            txtDefaultAccount.Text = My_DataRow["Code"].ToString();
            txtDefaultAccountDescription.Text = My_DataRow["Description"].ToString();
            hdfAllowOtherCurrency.Value = My_DataRow["AllowOtherCurrency"].ToString();


            ViewState["ImageButtonClicked"] = false;
            if (hdfDefaultAccounID.Value == "" || hdfDefaultAccounID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }

        }
        protected void txtRefDocNoTo_TextChanged(object sender, EventArgs e)
        {


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            //New Code - Nikhil
            if (hdfOrganizationunitID.Value == "" || hdfOrganizationunitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                return;
            }
            if (cmbCustomerType.SelectedValue == "" || cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                return;
            }
            if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)) && txtCustomerName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                return;
            }
            if ((Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)) && (hdfCustomerID.Value == "" || hdfCustomerID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }

            //New Code - Nikhil



            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoTo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.Eleven);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), 0, true, BL_Common.Common.Enum_SituationID.None);
                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdateto.SelectedDate = null;
                txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoTo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationUnitID, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(),0, BL_Common.Common.Enum_SituationID.One);
                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdateto.SelectedDate = null;
                txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, txtRefDocNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, 0);

                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdateto.SelectedDate = null;
                txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 11);
                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["Code"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdateto.SelectedDate = null;

            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, 0);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["Code"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdatefrom.SelectedDate = null;

            }
            else if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtRefDocNoForm.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow,
                   objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNoForm.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Eleven, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["Transactionnumber"].ToString();

                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                else
                    dtpRefdateto.SelectedDate = null;

            }
            ViewState["ImageButtonClicked"] = false;
            if (hdfRefDocNoToID.Value == "" || hdfRefDocNoToID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
            else
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);

        }
        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAccountingInformation_GeneralLedgerAccountID && Convert.ToInt32(ViewState["ItemBaseORNot"].ToString()) == 12140)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
                    //}
                    //else
                    //{
                    //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccount, false);
                    //}
                }
                if (varColumnUniqueName == pconst_grdAccountingInformation_RefDocSoftwareSubComponentID)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_RefDocSoftwareSubComponentID, false);
                }
                if (varColumnUniqueName == pconst_grdAccountingInformation_RefDocNo)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_RefDocNo, false);
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_Amount, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //multilanguage
        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"];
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
                                DataSet_Row[pconst_grdAccountingInformation_Delete] = false;
                                DataSet_Row[pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID] = 0;
                                //DataSet_Row[pconst_grdAccountingInformation_ActualRate] = grdAccountingInformation.Items[e.Item.ItemIndex][pconst_grdAccountingInformation_ActualRate].ToString();

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAccountingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAccountingInformation_Edit] = true;
                                ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountingInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString()));
                    ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {

                e.Canceled = true;
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);


            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            byte varAccoutDefinitionUsageTypeID = 0;

            if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Expense), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

            }
            else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue), 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Expense);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);

            }
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate,objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);

            hdfSearchComponent.Value = "";

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varGridEditableItem.ItemIndex, pconst_grdAccountingInformation_Amount, false);
            }
            else
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varGridEditableItem.ItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
            }
        }


        //protected void txtCostCenter_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow;
        //    System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_CostCenterCode.ToString()), out My_DataRow);
        //    (varGridEditableItem[pconst_grdAccountingInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    ViewState["SearchComponentButtonClicked"] = false;
        //}

        //protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        //{//**** Call Reference_QuickSearch ***
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow;
        //    System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

        //    if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)))
        //    {
        //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow);
        //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //        (varGridEditableItem[pconst_grdAccountingInformation_ReferenceID].Controls[0] as TextBox).Text = My_DataRow["ReferenceID"].ToString();
        //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
        //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = My_DataRow["TransactionDate"].ToString();
        //        //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

        //    }
        //    else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)))
        //    {
        //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow);
        //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //        (varGridEditableItem[pconst_grdAccountingInformation_ReferenceID].Controls[0] as TextBox).Text = My_DataRow["ReferenceID"].ToString();
        //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
        //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = My_DataRow["TransactionDate"].ToString();
        //        //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();

        //    }
        //    ViewState["SearchComponentButtonClicked"] = false;
        //}

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, cmbNumberingType.SelectedValue, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), cmbNumberingType.ID, out My_DataRow, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(cmbNumberingType.SelectedValue));
            //ViewState["ImageButtonClicked"] = false;
            //txtNumberingDescription.Text = My_DataRow["Description"].ToString();
            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }
        protected void cmbNoteType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbNumberingType.Items.Clear();
            //if (hdfOrganizationunitID.Value != "")
            //{
            //    //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            //    //{
            //    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            //    //}
            //    //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            //    //{
            //    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            //    //}

            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //        Set_Numbering_System_ViewState();
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

            //    }
            //    else
            //    {
            //        txtNumberingDescription.Text = "";
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            //        //Set_Focus_To_Next_Control(sender as Control);
            //        //Set_Focus_To_Next_Control();
            //    }
            //}
            //else
            //{
            //    //txtCustomerCode.Text = "";
            //    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            //}
            // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);
            cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
            if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            {
                chkAutoAdjust.Checked = true;
            }
            else
            {
                chkAutoAdjust.Checked = false;
            }
        }
        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
            {
            }
            else if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual)))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblNoteNumber.Font.Bold = true;
                lblNoteNumber.Font.Italic = false;
                rqfvNoteNumber.Enabled = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                lblNoteNumber.Font.Bold = false;
                lblNoteNumber.Font.Italic = true;
                rqfvNoteNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationunitcode);
        }


        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocCode"] = true;
                return;
            }
            if (hdfOrganizationunitID.Value != "")
            {
                if ((cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);
                    ViewState["ImageButtonClicked"] = false;
                    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    hdfSaleTypeGroupID.Value = My_DataRow["SaleTypeGroupID"].ToString();
                    txtSaleTypeGroupCode.Text = My_DataRow["SaleTypeGroupCode"].ToString();
                    txtSaleTypeGroupDescription.Text = My_DataRow["SaleTypeGroup"].ToString();
                    ViewState["CustomerID"] = hdfCustomerID.Value;
                    ViewState["CustomerCode"] = txtCustomerCode.Text;
                    ViewState["Customer"] = txtCustomerDescription.Text;
                    hdfGeneralLedgerAccountID.Value = My_DataRow["GeneralLedgerAccountID"].ToString();
                    if (hdfSaleTypeGroupID.Value != "" || hdfSaleTypeGroupID.Value != "0")
                    {
                        lblSaleTypeGroupCode.Font.Bold = true;
                        txtSaleTypeGroupCode.Enabled = true;
                        txtSaleTypeGroupDescription.Enabled = true;
                    }
                    currencyChange();
                    if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        cmbCurrency.Enabled = false;
                    }
                    else
                    {
                        txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                        txtExchangeRate.Enabled = true;
                        cmbCurrency.Enabled = true;
                    }
                    if (hdfCustomerID.Value == "")
                    {
                        //cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                    }

                }
                else
                {
                    txtCustomerCode.Text = "";
                    ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }
        }
        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            //if (grdAccountingInformation.Items.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_RefDocName"] = true;
            //    return;
            //}
            if (hdfOrganizationunitID.Value != "")
            {

                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
                txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
                ViewState["CustomerName"] = txtCustomerName.Text;
                if (txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerName);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtCustomerName.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }
        }

        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SalesPersonCode"] = true;
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationunitID.Value == "")
            {
                txtSalesPersonCode.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
            txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
            txtSalesPerson.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtSalesPersonCode);
            ViewState["ImageButtonClicked"] = false;

            ViewState["SalesPersonCode"] = txtSalesPersonCode.Text;
        }

        protected void txtPurposeCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationunitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurposeCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_Purpose, txtPurposeCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
                ViewState["ImageButtonClicked"] = false;
                hdfPurposeID.Value = My_DataRow["ID"].ToString();
                txtPurposeCode.Text = My_DataRow["Code"].ToString();
                txtPurposeDescription.Text = My_DataRow["Description"].ToString();
                if (hdfPurposeID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else
            {
                txtPurposeCode.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }

        }

        protected void txtCustomerNoteTypeCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationunitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtCustomerNoteTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerNoteTypeCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.CustomerDebitCreditNote_CustomerNoteType, txtCustomerNoteTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                ViewState["ImageButtonClicked"] = false;
                hdfCustomerNoteTypeID.Value = My_DataRow["ID"].ToString();
                txtCustomerNoteTypeCode.Text = My_DataRow["Code"].ToString();
                txtCustomerNoteTypeDescription.Text = My_DataRow["Description"].ToString();
                if (hdfCustomerNoteTypeID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerNoteTypeCode);
                }
            }
            else
            {
                txtCustomerNoteTypeCode.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }

        }


        protected void txtOrganizationunitcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdAccountingInformation.Items.Count != 0)
            {
                //BL_Common.Error_Message.ShowConfirm((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationunitcode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationunitcode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();


            if (hdfOrganizationunitID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitdescription);
                //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //}
                //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //}

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

                }
                else
                {
                    txtNumberingDescription.Text = "";
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    //Set_Focus_To_Next_Control(sender as Control);
                    //Set_Focus_To_Next_Control();
                }
            }
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                currencyChange();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
            }
            ViewState["Remember_OU"] = txtOrganizationunitcode.Text.Trim();
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
            Set_Focus_To_Next_Control(txtOrganizationunitcode);
        }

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

        protected void txtPaytermCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationunitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPaytermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaytermCode.ID, out My_DataRow, 0, 0, txtPaytermCode.Text, 0, 0, false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ViewState["ImageButtonClicked"] = false;
                hdfPaytermID.Value = My_DataRow["ID"].ToString();
                txtPaytermCode.Text = My_DataRow["Code"].ToString();
                txtPayterm.Text = My_DataRow["Description"].ToString();
                if (hdfPaytermID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtPurposeCode);
                }
            }
            else
            {
                txtPayterm.Text = "";
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }
        }

        protected void dsRefDocSoftwareSubComponentID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.LoginLanguageID, true);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    }
                }
                if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                {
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
                else
                {
                    if (hdfSearchComponent.Value != "")
                    {
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                        if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue))
                        {
                            txtRefDocNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), e);
                        }
                        else if (Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) || Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                        {
                            if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                            {
                                txtRefDocNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), e);
                            }
                        }
                    }
                }
                ViewState["SearchComponentButtonClicked"] = false;
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Currency"] = true;
                return;
            }
            currencyChange();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            Set_Focus_To_Next_Control(cmbCurrency);
        }

        protected void currencyChange()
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
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.Enabled = true;
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            //}
            //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            //}

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationunitcode);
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

                        if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), (ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote);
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
                                txtNoteNumber.Text = ViewState["CustomerDebitCreditNoteNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerDebitCreditNoteNo"];
                                }
                            }
                            ViewState["CustomerDebitCreditNoteNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                                txtOrganizationunitcode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationunitcode.Text = ViewState["Remember_OU"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationunitcode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                                currencyChange();
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                                Set_Focus_To_Next_Control(cmbCurrency);
                            }
                            else
                            {
                                cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            }
                            ViewState["ConfirmationPostBack_Currency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID.ToString(), false);

                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SalesPersonCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtSalesPersonCode_TextChanged(sender, e);
                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                                Set_Focus_To_Next_Control(txtSalesPersonCode);
                            }
                            else
                            {
                                txtSalesPersonCode.Text = ViewState["SalesPersonCode"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            }
                            ViewState["ConfirmationPostBack_SalesPersonCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID.ToString(), false);

                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                //hdfCustomerID.Value = "";
                                //txtCustomerCode.Text = "";
                                //txtCustomerDescription.Text = "";
                                //txtCustomerName.Text = "";
                                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                SetCustomerControl();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                            }
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                //hdfCustomerID.Value = "";
                                //txtCustomerCode.Text = "";
                                //txtCustomerDescription.Text = "";
                                ////txtCustomerName.Text = "";
                                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                //SetCustomerControl();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }



                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                                txtCustomerCode_TextChanged(sender, e);

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }
                            else
                            {
                                //hdfCustomerID.Value = ViewState["CustomerID"].ToString();
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                                //txtCustomerDescription.Text = ViewState["Customer"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }
                            ViewState["ConfirmationPostBack_RefDocCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocName"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                //hdfCustomerID.Value = "";
                                //txtCustomerCode.Text = "";
                                //txtCustomerDescription.Text = "";
                                txtCustomerName.Text = "";
                                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                //SetCustomerControl();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote)] = null;
                                txtCustomerName_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                            }
                            else
                            {
                                txtCustomerName.Text = ViewState["CustomerName"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                            }
                            ViewState["ConfirmationPostBack_RefDocName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerName.ID.ToString(), false);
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

                            //string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote:
                                        {
                                            if (varSearchComponent[2].ToString() == txtNoteNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerDrCrNoteID);
                                                //varControlArrayList.Add(hdfSundryReceiptRefer);
                                                varControlArrayList.Add(txtNoteNumber);
                                                varControlArrayList.Add(dtpNoteDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfCustomerDrCrNoteID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    txtReversalNumber.Text = "";
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerDrCrNoteID);
                                                //varControlArrayList.Add(hdfSundryReceiptRefer);
                                                varControlArrayList.Add(txtReversalNumber);
                                                //varControlArrayList.Add(dtpNoteDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtReversalNumber.Text.Trim() != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    txtNoteNumber.Text = "";
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesPersonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesPersonID);
                                                varControlArrayList.Add(txtSalesPersonCode);
                                                varControlArrayList.Add(txtSalesPerson);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtSalesPersonCode);
                                                ViewState["SalesPersonCode"] = txtSalesPersonCode.Text;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                varControlArrayList.Add(cmbCurrency);

                                                varControlArrayList.Add(null);//SaleTypeID
                                                varControlArrayList.Add(null);//SaleTypeCode
                                                varControlArrayList.Add(null);//SaleTypeDescription
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                varControlArrayList.Add(hdfSaleTypeGroupID);
                                                varControlArrayList.Add(txtSaleTypeGroupCode);
                                                varControlArrayList.Add(txtSaleTypeGroupDescription);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_39, varSearchComponent.Length);

                                                currencyChange();
                                                if (Convert.ToString(cmbCurrency.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    cmbCurrency.Enabled = false;
                                                }
                                                else
                                                {
                                                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                                                    txtExchangeRate.Enabled = true;
                                                    cmbCurrency.Enabled = true;
                                                }

                                                ViewState["CustomerID"] = hdfCustomerID.Value;
                                                ViewState["CustomerCode"] = txtCustomerCode.Text;
                                                ViewState["Customer"] = txtCustomerDescription.Text;
                                                if (hdfCustomerID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtCustomerCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomerName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtCustomerName.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtCustomerName);
                                                }
                                                ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup://Vivek
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleTypeGroupCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleTypeGroupID);
                                                varControlArrayList.Add(txtSaleTypeGroupCode);
                                                varControlArrayList.Add(txtSaleTypeGroupDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (txtSaleTypeGroupCode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPaytermCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPaytermID);
                                                varControlArrayList.Add(txtPaytermCode);
                                                varControlArrayList.Add(txtPayterm);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfCustomerID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtPurposeCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationunitcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationunitID);
                                                varControlArrayList.Add(txtOrganizationunitcode);
                                                varControlArrayList.Add(txtOrganizationunitdescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationunitID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                }
                                                Set_Combo_Value_OnTextChange();
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                    }
                                                    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                                                    }
                                                    else
                                                    {
                                                        Set_Focus_To_Next_Control(txtOrganizationunitcode);
                                                    }
                                                }
                                                else
                                                {
                                                    txtNumberingDescription.Text = "";
                                                    Set_Focus_To_Next_Control(txtOrganizationunitcode);
                                                    //Set_Focus_To_Next_Control(sender as Control);
                                                    //Set_Focus_To_Next_Control();
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPurposeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPurposeID);
                                                varControlArrayList.Add(txtPurposeCode);
                                                varControlArrayList.Add(txtPurposeDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfPurposeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtPurposeCode);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtCustomerNoteTypeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerNoteTypeID);
                                                varControlArrayList.Add(txtCustomerNoteTypeCode);
                                                varControlArrayList.Add(txtCustomerNoteTypeDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfCustomerNoteTypeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerNoteTypeCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtCustomerNoteTypeCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfRefDocNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfRefDocNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfRefDocNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfRefDocNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfRefDocFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfRefDocNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (hdfRefDocFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (hdfRefDocNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefdatefrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
                                        {


                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtFrom);
                                                //if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice).ToString())
                                                //{
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                //}
                                                //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice).ToString())
                                                //{
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                //}
                                                //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased).ToString())
                                                //{
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                //}
                                                //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased).ToString())
                                                //{
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);
                                                //}
                                                if (hdfRefDocNoFromID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtTo);
                                                //if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice).ToString())
                                                //{
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                //}
                                                //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice).ToString())
                                                //{
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                //}
                                                //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased).ToString())
                                                //{
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                //}
                                                //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased).ToString())
                                                //{
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);
                                                //}
                                                if (hdfRefDocNoToID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                                                }
                                            }
                                            else if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_RefDocNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox);

                                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                                    //if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice).ToString())
                                                    //{
                                                    //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    //}
                                                    //else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice).ToString())
                                                    //{
                                                    //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    //}
                                                    //else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased).ToString())
                                                    //{
                                                    //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    //}
                                                    //else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_NonItemBased).ToString())
                                                    //{
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    //}
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdAccountingInformation_Row"] = null;
                                            }
                                        }

                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfRefDocNoFromID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoForm);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfRefDocNoToID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


                                            if (varSearchComponent[2].ToString() == txtDefaultAccount.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDefaultAccounID);
                                                varControlArrayList.Add(txtDefaultAccount);
                                                varControlArrayList.Add(txtDefaultAccountDescription);
                                                varControlArrayList.Add(hdfAllowOtherCurrency);

                                                // varControlArrayList.Add(null);

                                                // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfDefaultAccounID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultAccount);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }

                                            }
                                            else //if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_GeneralLedgerAccountCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdAccountingInformation_Row"] = null;
                                            }
                                        }
                                        break;


                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                        //    {
                                        //        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        //        if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                        //        {
                                        //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                        //            if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_CostCenterCode)
                                        //            {
                                        //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterID].Controls[0] as RadNumericTextBox);
                                        //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterCode].Controls[0] as TextBox);
                                        //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenter].Controls[0] as TextBox);

                                        //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //                hdfSearchComponent.Value = "";
                                        //            }
                                        //            Session["grdAccountingInformation_Row"] = null;
                                        //        }
                                        //    }
                                        //    break;
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }

                    }
                    break;
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        // case when payment to custmomer

        protected void lnkbtnCostCenter_Click(object sender, EventArgs e)
        {

            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                return;
            }
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomerName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                return;
            }

            if (txtBasicAmount.Text == "")
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(-1," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote) + "," + Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtCustomerDescription.Text.Trim() == "" ? txtCustomerName.Text.Trim() : txtCustomerDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text.Trim())) + "',0,false)", true);
        }

        // case when payment to others
        // cost center related code......

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAccountID, varCustomerDebitCreditNoteDetailID;
            decimal varAmount;

            varAccountID = Convert.ToInt32((item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text));
            varCustomerDebitCreditNoteDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_CustomerDebitCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text);

            if (varAccountID == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox));
                }
                return;
            }
            else if (varAmount == 0)
            {
                ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote) + "," + Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varCustomerDebitCreditNoteDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "',0, false)", true);
        }
        //>>>>>>.


        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //             //Set_Calendar_Property(sender, varSelectedDate);
        //             Set_Focus_To_Next_Control((sender as TextBox));
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calNoteDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calNoteDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpNoteDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}
        //protected void calCustomerNoteDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceCustomerNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calCustomerNoteDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpCustomerNoteDate);
        //}
        //protected void calRefdatefrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdatefrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdatefrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpRefdatefrom);
        //}
        //protected void calRefdateto_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdateto.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdateto.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpRefdateto);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpNoteDate.ID)
        //    {
        //        calNoteDate.VisibleDate = varDate;
        //        calNoteDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpCustomerNoteDate.ID)
        //    {
        //        calCustomerNoteDate.VisibleDate = varDate;
        //        calCustomerNoteDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpRefdatefrom.ID)
        //    {
        //        calRefdatefrom.VisibleDate = varDate;
        //        calRefdatefrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpRefdateto.ID)
        //    {
        //        calRefdateto.VisibleDate = varDate;
        //        calRefdateto.SelectedDate = varDate;
        //    }

        //}
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                grdAccountingInformation.Rebind();
                return;
            }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0], null, null, true);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet),
                    Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
                    Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
            }
            if (txtNetAmount.Text == "0")
            {
                txtNetAmount.Text = txtGrossAmount.Text;
                ViewState["NetAmount"] = txtNetAmount.Text;
            }
            txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 0).ToString();
            objWS_General.Dispose();
        }
        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TotalAmount]);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TCDAmount] = Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text));//((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TCAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_Discount] = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_Edit] = true;
                }
            }

            ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
        }
        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromGetDetail, int varReferencedocumenttype)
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
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceTCD);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDirectSaleTCDID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, 0, 0, 0,
                    objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromGetDetail == true && varReferencedocumenttype == 12013)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice,
                    Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromGetDetail == true && varReferencedocumenttype == 3046)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                    Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromGetDetail == true && varReferencedocumenttype == 12021)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice,
                    Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromGetDetail == true && varReferencedocumenttype == 5172)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                    Convert.ToInt32(ViewState["ReferenceDocumentID"]), Convert.ToInt32(ViewState["ReferenceDocumentRefID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote,
                    Convert.ToInt32(ViewState["CustomerDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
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
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            if ((ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToBoolean(row["Delete"]) == false)
                    {
                        if (Convert.ToByte(row["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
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
                }
                txtTCDAmount.Text = (varTotalAmount).ToString();
                txtDiscount.Text = varTotalDiscountAmount.ToString();

                txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
                                    (

                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 0).ToString();
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;

                }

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
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = null;
                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                }
            }

        }

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD,
                pconst_grdInvoiceTCD_Percentage,
                pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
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

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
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

        protected void Update_Single_Row_In_Dataset_TCD(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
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
                                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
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
                                ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_CDCNote"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["Common_Invoice_TCD_DataSet_CDCNote"] = SQL_MyDataSet_Detail_Information;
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

        private void Set_Invoice_TCD()
        {
            if (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] != null)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }

                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                     ) +
                                      (
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                    txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 0).ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["CustomerDebitCreditNoteTCDID"]), false, 0);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "";
                    txtGSTAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    txtDebitBaseamount.Text = Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text), 2).ToString();
                }
                grdInvoiceTCD.Rebind();
                objWS_General.Dispose();
            }
        }
        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromGetDetail, int varReferencedocumenttype)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varDirectSaleTCDID, varFromGetDetail, varReferencedocumenttype) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_CDCNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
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

            varOrganizationunitID = Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value);
            WS_DentaSoft.WS_Reports objWS_Report;
            objWS_Report = new WS_DentaSoft.WS_Reports();


            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));
            if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument,
            varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness,
            varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID,
            varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate,
            varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName,
            varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText,varOrderBy,varShowRemarksParticular, varOrganizationunitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnOpenGL);
                return;
            }

        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtNoteNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_DebitCreditNote_Reversal);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;


                DataTable table;
                table = SQL_MyDataSet_Detail_Information.Tables[0];
                object sumObject, sumObject1;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 2)).ToString();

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

        #region Delete_From_DataSet
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            /* Reversal Validation */
            DataSet Sql_MyDataSet1 = new DataSet();
            Sql_MyDataSet1 = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"];

            string varReturnValue = "";
            for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                varReturnValue = objWS_Account.RM_ACC_TCustomerDebitCreditNote_SavingValidations_Detail_Delete(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                    Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                    Convert.ToInt16((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]),
                Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocID"]),
                Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["RM_ACC_TCustomerDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountID"]), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //switch (varReturnValue)
                //{
                //    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                //        {
                //            ajxmngr.Alert((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                //            return;
                //        }
                //}
                if (varReturnValue != "")
                {
                    ajxmngr.Alert(varReturnValue);
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                    return;
                }
            }

            objWS_Account = new WS_DentaSoft.WS_Account();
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
                Sql_MyDataSet = (DataSet)ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"];
                try
                {


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows.Count;

                    int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["CustomerDebitCreditNoteID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TCustomerDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.RM_ACC_TCustomerDebitCreditNote_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["RM_ACC_TCustomerDebitCreditNote_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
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
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());

                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                    Sql_MyDataSet1 = null;
                }
            }
        }

        protected void dtpNoteDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Check for Lock setup
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (dtpNoteDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote), Convert.ToInt32(objLogin_Information.LoginUserID), dtpNoteDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpNoteDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["RM_ACC_TCustomerDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }
    }
}
