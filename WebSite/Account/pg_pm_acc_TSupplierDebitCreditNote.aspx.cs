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
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TSupplierDebitCreditNote : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Admin objWS_Admin;
        //WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_General objWS_General;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote = 0;
        const byte pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;
        const string pconst_grdAccountingInformation_Edit = "Edit";
        const string pconst_grdAccountingInformation_Delete = "Delete";
        const string pconst_grdAccountingInformation_SupplierDebitCreditNoteDetailID = "SupplierDebitCreditNoteDetailID";
        const string pconst_grdAccountingInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAccountingInformation_SupplierDebitCreditNoteID = "SupplierDebitCreditNoteID";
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

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";


        const int pconst_grdAccountingInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountingInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountingInformation_ColIndex_SupplierDebitCreditNoteDetailID = 2;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdAccountingInformation_ColIndex_SupplierDebitCreditNoteID = 4;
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



        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvNoteNumber.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNoteDate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvNoteType.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqvfSupplierCode.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqvfSupplierType.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvSupplierName.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvBasicAmount.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvSupplierCodeDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSupplierTypeDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvsupplierNameDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvCurrencyDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvOrganizationUnitCodeDetail.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvcmbReferencedocumenttype.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                //rqfvPurchaseTypeGroupcode.ErrorMessage = (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] == null ? null : (ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] == null ? null : (ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);

                // BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //  BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
        }

        #endregion

        protected void Set_Combo_Value_OnTextChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //}
                //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //}

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            }
        }

        //private void statusChanged()
        //{
        //    if ((bool)ViewState["ScreenInEditMode"] == true)
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            pnlReversalInfo.Enabled = true;
        //            lblReversalDate.Font.Bold = true;
        //            rqfvReversalDate.Enabled = true;

        //        }
        //        else
        //        {
        //            pnlReversalInfo.Enabled = false;
        //            lblReversalDate.Font.Bold = false;
        //            rqfvReversalDate.Enabled = false;
        //        }
        //    }
        //    else
        //    {
        //        pnlReversalInfo.Enabled = true;
        //        lblReversalDate.Font.Bold = false;
        //        rqfvReversalDate.Enabled = false;
        //    }
        //}



        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;
                //*** Screen wise changes
                ViewState["SupplierDebitCreditNoteID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                cmbNoteType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierCreditDebitSoftwareSubComponentID"].ToString();
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                Set_Combo_Value_OnTextChange();
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                //txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                txtBasicAmount_TextChanged(null, null);
                txtBasicAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Amount"].ToString());

                // cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                //statusChanged();;
                //cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                //txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtNoteNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                //Set_Calendar_Property(dtpNoteDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfPurposeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeID"].ToString();
                txtPurposeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeCode"].ToString();
                txtPurposeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineType"].ToString();
                hdfSupplierNoteTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteTypeUserDefineTypeID"].ToString();
                txtSupplierNoteTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteTypeUserDefineTypeCode"].ToString();
                txtSupplierNoteTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteTypeUserDefineType"].ToString();
                chkAdjust.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AutoAdjust"].ToString());
                /////
                hdfPurchaseTypeGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"].ToString();
                txtPurchaseTypeGroupcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"].ToString();
                txtPurchaseTypeGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurchaseCategory"].ToString();
                //txtAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                //txtBalAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["BalanceAmount"].ToString();
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                if (hdfPurchaseTypeGroupID.Value != "" && hdfPurchaseTypeGroupID.Value != "0")
                {
                    imgbtnPurchaseTypeGroup.Enabled = false;
                    txtPurchaseTypeGroupcode.Enabled = false;
                }
                else
                {
                    imgbtnPurchaseTypeGroup.Enabled = true;
                    txtPurchaseTypeGroupcode.Enabled = true;
                }


                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteDate"].ToString() == "")
                {
                    dtpSupplierNoteDate.SelectedDate = null;
                    //Set_Calendar_Property(txtSupplierNoteDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpSupplierNoteDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteDate"]);
                    //Set_Calendar_Property(txtSupplierNoteDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteDate"]));
                }
                txtSupplierNoteNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteNumber"].ToString();//Added by ViVek
                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                //txtBasicAmount_TextChanged(null,null);
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();

                cmbSupplierType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();

                if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtSupplierName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();
                    //txtSupplierCode.Text = "";
                }
                else
                {
                    hdfSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                    txtSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                    txtSupplierDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();

                }

                //SetSupplierControl();
                ChangeInvoiceToSupplier();
                ActivateRelatedButtons();
                ViewState["SupplierType"] = cmbSupplierType.SelectedValue;
                ViewState["SupplierID"] = hdfSupplierID.Value;
                ViewState["SupplierCode"] = txtSupplierCode.Text;
                ViewState["Supplier"] = txtSupplierDescription.Text;
                ViewState["SupplierName"] = txtSupplierName.Text;
                ViewState["RecordToBeDeleted"] = false;
                hdfPaytermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPaytermCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayterm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                //cmbRounfoffto.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["RoundTypeID"].ToString();
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //cmbPayMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                txtCreditbaseamount.Text = txtNetAmount.Text;
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                cmbCurrency.Enabled = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                //Grid New Code
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count.ToString());
                cmbNoteType.Enabled = false;
                //cmbStatusChanged();
                //statusChanged();

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                Set_Operation_Button();
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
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
            //objWS_Logistic = new WS_MetaCube.WS_Logistic();
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenterDetailDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                else if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountingInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0], pconst_grdAccountingInformation_GeneralLedgerAccountCode, pconst_grdAccountingInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                else if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAccountingInformation, (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAccountingInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_ColIndex_RefDocSoftwareSubComponentID, pconst_grdAccountingInformation_ColIndex_RefDocID, pconst_grdAccountingInformation_ColIndex_RefDocReferenceID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                //           Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                //          Convert.ToDateTime(dtpNoteDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                //          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One) && Convert.ToInt32(ViewState["ItemBaseOrNot"].ToString()) == 12102)
                //{
                //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchaseTypeGroupcode.Text);
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpNoteDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue),
                                Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                            objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                {
                    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchaseTypeGroupcode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToInt32(ViewState["ItemBaseOrNot"].ToString()) == 12102 && (hdfPurchaseTypeGroupID.Value == "0" || hdfPurchaseTypeGroupID.Value == ""))
                {
                    ajxmngr.Alert("Please Provide Purchase Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((dtpSupplierNoteDate.SelectedDate != null))
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierNoteDate.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())).Date)
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSupplierNoteDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                //}

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = SQL_MyDataSet_MultiLanguage_Information;

                //if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                //{
                //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet);

                //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Debit)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = SQL_MyDataSet_MultiLanguage_Information;
                //}
                if (Convert.ToDecimal(txtBasicAmount.Text == "" ? "0" : txtBasicAmount.Text) == 0)
                {
                    ajxmngr.Alert("Please Provide Basic Amount.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                double varTotalAmount = 0;
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                    {
                        if ((((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountCode"]).ToString()) == "" && Convert.ToInt32(ViewState["ItemBaseOrNot"].ToString()) == 12103)
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToDecimal(((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["Amount"]).ToString()) == Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if ((((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]).ToString()) == "" || (((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]).ToString()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocSoftwareSubComponentID, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if ((((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocNo"]).ToString()) == "")
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        varTotalAmount = varTotalAmount + Convert.ToDouble((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TotalAmount]);
                        if (Convert.ToDouble(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, varTotalAmount.ToString())) != Convert.ToDouble(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtCreditbaseamount.Text.Trim())))
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }
                //for (int i = 0; i < (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                //    {
                //        if (Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_GeneralLedgerAccountID].ToString() == "" ? "0" : (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_GeneralLedgerAccountID].ToString()) == 0 && Convert.ToInt32(ViewState["ItemBaseOrNot"].ToString()) == 12102)
                //        {
                //            ajxmngr.Alert("Please Provide Account Code.");
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                // header part cost center validation
                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] == null)
                {
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);

                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] != null)
                {
                    if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Tables.Contains("-1".ToString()) == true)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Tables["-1".ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                        int varSupplierDebitCreditNoteDetailID;
                        decimal varAmount;
                        varSupplierDebitCreditNoteDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_SupplierDebitCreditNoteDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1)]);

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetailDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSupplierDebitCreditNoteDetailID, false);

                            if (SQL_MyDataSet_CostCenterDetailDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetailDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                //{
                byte varReturnValue = 0;


                //For Deactivate and Header ARD                    
                varReturnValue = objWS_Account.PM_ACC_TSupplierDebitCreditNote_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), 0, Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginReferenceID, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierNoteTypeID.Value), Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value), objLogin_Information.LoginCompanyID, Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));


                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayterm);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierNoteNumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                        {
                            if ((hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (txtSupplierName.Text.Trim() != "")
                            {
                                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);

                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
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


                //For Supplier

                varReturnValue = 0;
                if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
                {
                    varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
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
                }
                //For Supplier
                //// For Suppiler 30/08/2017
                if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToDateTime(dtpNoteDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                    0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                {
                    ajxmngr.Alert("General Ledger Account is not available for : " + txtSupplierCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //}

                //For Ref Doc Validation
                //double varTotalAmount = 0;
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                    {
                        varReturnValue = objWS_Account.PM_ACC_TSupplierDebitCreditNote_SavingValidations_Detail(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), Convert.ToInt16((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocID"]), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountID"]), objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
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
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                {
                                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        //For Amount Validation Not Less than Ref Doc
                        if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote))
                        {

                            if ((((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocNo"]).ToString()) != "")
                            {
                                if ((((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["Amount"]) != DBNull.Value) && (((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocBalanceAmount"]) != DBNull.Value))
                                {
                                    if (Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["Amount"]) > Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocBalanceAmount"]))
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }

                            }
                        }


                        //For Amount Validation

                        //varTotalAmount = varTotalAmount + Convert.ToDouble((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TotalAmount]);

                    }

                }
                //if (varTotalAmount != Convert.ToDouble(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text.Trim())))
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if ((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows.Count > 0)
                //{
                //    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false &&//Srinivas
                //            BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                //            Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                //            Convert.ToDateTime(dtpEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //        {
                //            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                //            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                if ((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete]) == false &&
                           //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                           Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                            BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue)
                            , 0,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                            Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.TDS ? (byte)BL_Common.Common.Enum_DebitCredit.Credit : (byte)BL_Common.Common.Enum_DebitCredit.Debit,
                            // (byte)BL_Common.Common.Enum_DebitCredit.Debit,
                            Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                            ) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0].Rows[i]["TCD"]);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }
                //}
                /* Reversal Validation */
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //DataSet Sql_MyDataSet = new DataSet();
                //Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"];

                //if (dtpReversalDate.SelectedDate == null)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblNoteDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text))).Date < Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"] == DBNull.Value ? objLogin_Information.ServerDate.Date : Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).Date)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //******\\******//
                //byte varReturnValue1 = 0;
                //for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                //{

                //    varReturnValue1 = objWS_Account.PM_ACC_TSupplierDebitCreditNote_SavingValidations_Detail(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), Convert.ToInt16((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocID"]), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountID"]), objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //    switch (varReturnValue1)
                //    {
                //        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                //            {
                //                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //    }

                //}
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtNoteNumber.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteID"] = ViewState["SupplierDebitCreditNoteID"];
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierCreditDebitSoftwareSubComponentID"] = cmbNoteType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtNoteNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeID"] = Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineTypeCode"] = txtPurposeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurposeUserDefineType"] = txtPurposeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteTypeUserDefineTypeID"] = Convert.ToInt32(hdfSupplierNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierNoteTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteTypeUserDefineTypeCode"] = txtSupplierNoteTypeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteTypeUserDefineType"] = txtSupplierNoteTypeDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"] = hdfPurchaseTypeGroupID.Value == "" ? "0" : hdfPurchaseTypeGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"] = txtPurchaseTypeGroupcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PurchaseCategory"] = txtPurchaseTypeGroup.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text;

                if (dtpSupplierNoteDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierNoteDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierNoteDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplierDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPaytermCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayterm.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["RoundTypeID"] = cmbRounfoffto.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();

                // Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPayMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                Sql_MyDataSet.AcceptChanges();
                ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] = Sql_MyDataSet;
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

        private void Set_Grid_Value_From_DataSet(int varSupplierDebitCreditNoteID, int varReferenceID, bool varFromPageLoad, byte varSituationID, DataSet varDetailDataset)
        {
            try
            {
                if (Search_Detail_Information(varSupplierDebitCreditNoteID, varReferenceID, varFromPageLoad, varSituationID, varDetailDataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountingInformation);

                    grdAccountingInformation.DataSource = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"];
                    //grdAccountingInformation.VirtualItemCount = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Count;
                    if ((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Count != 0)
                    {
                        ViewState["RefDocID"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["RefDocID"].ToString();
                        ViewState["RefDocReferenceID"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                        if ((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[0]["PurchaseCategoryID"].ToString() != "0")
                        {
                            lblPurchaseTypeGroup.Font.Bold = true;
                            txtPurchaseTypeGroupcode.Enabled = true;
                            txtPurchaseTypeGroup.Enabled = true;
                            imgbtnPurchaseTypeGroup.Enabled = true;
                            //rqfvPurchaseTypeGroupcode.Visible = true;
                            hdfPurchaseTypeGroupID.Value = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[0]["PurchaseCategoryID"].ToString();
                            txtPurchaseTypeGroupcode.Text = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[0]["PurchaseCategoryCode"].ToString();
                            txtPurchaseTypeGroup.Text = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[0]["PurchaseCategory"].ToString();
                            //txtDebitBaseamount.Text = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[0]["RefDocAmount"].ToString();
                        }
                        else
                        {
                            lblPurchaseTypeGroup.Font.Bold = false;
                            imgbtnPurchaseTypeGroup.Enabled = false;
                            txtPurchaseTypeGroupcode.Enabled = false;
                            txtPurchaseTypeGroup.Enabled = false;
                            //rqfvPurchaseTypeGroupcode.Visible = false;
                            hdfPurchaseTypeGroupID.Value = "";
                            txtPurchaseTypeGroupcode.Text = "";
                            txtPurchaseTypeGroup.Text = "";
                        }
                        ViewState["ItemBaseOrNot"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[0]["ItemBaseOrNot"].ToString();
                    }
                    //grdAccountingInformation.CurrentPageIndex = 0;
                    grdAccountingInformation.DataBind();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierDebitCreditNoteID, int varReferenceID, bool varFromClearScreen, byte varSituationID, DataSet varDetailDataset)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varSupplierDebitCreditNoteID == 0 && varFromClearScreen == true && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountingInformation);
                    ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["PM_ACC_TSupplierDebitCreditNoteDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierDebitCreditNoteID == 0 && varFromClearScreen == false && varSituationID != (byte)BL_Common.Common.Enum_SituationID.One)
                {
                    (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PM_ACC_TSupplierDebitCreditNoteDetail_Original"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    returnVal = objWS_Account.PM_acc_tsupplierdebitcreditnote_Search_Detail_Information(
                        0,
                        varReferenceID,
                        Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                        varSupplierDebitCreditNoteID,
                        Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                        Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                        txtSupplierName.Text.Trim(),
                        Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue),
                        txtRefDocNoForm.Text.Trim(),
                        txtRefDocNoTo.Text.Trim(),
                        Convert.ToDateTime(dtpRefdatefrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdatefrom.SelectedDate.ToString()))),
                        Convert.ToDateTime(dtpRefdateto.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpRefdateto.SelectedDate.ToString()))),
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToDecimal(txtRefDocBalAmtFrom.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRefDocBalAmtFrom.Text.Trim())),
                        Convert.ToDecimal(txtRefDocBalAmtTo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRefDocBalAmtTo.Text.Trim())),
                        Convert.ToInt32(hdfDefaultAccounID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultAccounID.Value),
                        chkAdjust.Checked,
                        varSituationID, txtSupplierinvno.Text,
                        varDetailDataset,
                        out SQL_MyDataSet_Detail_Information,
                            out SQL_MyDataAdapter
                        );

                    ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //if (varSituationID == (byte)BL_Common.Common.Enum_SituationID.One)
                        //{
                        //    (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        //}
                        //else
                        //{
                        //    ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                        //}
                        //ViewState["PM_ACC_TSupplierDebitCreditNoteDetail_Original"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Copy();
                    }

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

        protected void txtBasicAmount_TextChanged(object sender, EventArgs e)
        {
            //txtCreditbaseamount.Text = txtBasicAmount.Text;
            txtGrossAmount.Text = txtBasicAmount.Text;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAdjust);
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

        #region Clear
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                // cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNoteType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                if (arrArgumentClearPage.GetUpperBound(0) == -1)
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                txtNoteNumber.Text = "";
                dtpNoteDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;

                hdfPurposeID.Value = "";
                txtPurposeCode.Text = "";
                lblStatusSet.Text = "";
                txtPurposeDescription.Text = "";
                hdfSupplierDrCrNoteID.Value = "";
                txtSupplierNoteNumber.Text = "";
                hdfSupplierNoteTypeID.Value = "";
                txtSupplierNoteTypeCode.Text = "";
                txtSupplierNoteTypeDescription.Text = "";

                cmbSupplierType.Enabled = false;
                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                rqfvSupplierName.Enabled = false;

                txtSupplierCode.ReadOnly = true;
                imgbtnSupplierCode.Enabled = false;
                rqvfSupplierCode.Enabled = false;

                cmbSupplierType.SelectedValue = "";
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                txtSupplierName.Text = "";

                ChangeInvoiceToSupplier();

                dtpSupplierNoteDate.SelectedDate = null;

                hdfPaytermID.Value = "";
                txtPaytermCode.Text = "";
                txtPayterm.Text = "";
                txtSupplierinvno.Text = "";
                hdfPurchaseTypeGroupID.Value = "";
                txtPurchaseTypeGroupcode.Text = "";
                txtPurchaseTypeGroup.Text = "";

                imgbtnPurchaseTypeGroup.Enabled = true;
                txtPurchaseTypeGroupcode.Enabled = true;

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtGrossAmount.Text = "";
                txtNetAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtNetAmount.Text = "";

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";

                chkAdjust.Checked = false;

                txtRemark.Text = "";

                //Grid New Code
                ViewState["StatusID"] = 0;
                ViewState["DataSet_RowCounter"] = -1;

                ViewState["SupplierDebitCreditNoteID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ImageButtonClicked"] = false;
                //(ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Clear();

                ViewState["ConfirmationPostBack_cmbNoteType"] = false;
                ViewState["ConfirmationPostBack_Currency"] = false;
                ViewState["Remember_cmbNoteType"] = "";
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["Remember_OU"] = "";
                ViewState["SupplierType"] = 0;
                ViewState["SupplierID"] = 0;
                ViewState["SupplierCode"] = "";
                ViewState["Supplier"] = "";
                ViewState["SupplierName"] = "";
                ViewState["RecordToBeDeleted"] = false;
                ViewState["Currency"] = "";
                //cmbStatusChanged();
                cmbCurrency.Enabled = true;
                Set_Default_Value_In_Controls_As_Per_RoleType();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.None, null);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                //Set_Calendar_Property(txtNoteDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtSupplierNoteDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRefdatefrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRefdateto, objLogin_Information.ServerDate);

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
                txtReversalNumber.Text = "";
                txtDebitBaseamount.Text = "";
                txtCreditbaseamount.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                cmbReferencedocumenttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                cmbNumberingSystem.Enabled = true;
                cmbNoteType.Enabled = true;

                txtBasicAmount.Text = "";


                txtRefDocNoForm.Text = "";
                hdfRefDocFromReferenceID.Value = "";
                hdfRefDocNoFromID.Value = "";
                txtRefDocNoTo.Text = "";
                hdfRefDocNoToID.Value = "";
                hdfRefDocNoToReferenceID.Value = "";
                dtpRefdatefrom.SelectedDate = null;
                dtpRefdateto.SelectedDate = null;
                txtRefDocBalAmtFrom.Text = "";
                txtRefDocBalAmtTo.Text = "";

                txtDefaultAccount.Text = "";
                txtDefaultAccountDescription.Text = "";
                hdfDefaultAccounID.Value = "";
                hdfAllowOtherCurrency.Value = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ActivateRelatedButtons();
                Session["PM_ACC_TSupplierDebitCreditNote_DataAdapter"] = null;
                ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] = null;
                //statusChanged();;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Search_Default

        private void Search_Default_Purpose()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose, "", false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out SQL_MyDataAdapter, out Sql_MyDataSet);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfPurposeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtPurposeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtPurposeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfPurposeID.Value = "";
                txtPurposeCode.Text = "";
                txtPurposeDescription.Text = "";
            }

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType, "", false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out SQL_MyDataAdapter, out Sql_MyDataSet);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfSupplierNoteTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtSupplierNoteTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtSupplierNoteTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfSupplierNoteTypeID.Value = "";
                txtSupplierNoteTypeCode.Text = "";
                txtSupplierNoteTypeDescription.Text = "";
            }

        }
        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ///BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoteType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.SupplierDebitCreditNote_NoteType, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.LoginLanguageID, true);
        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.Enabled = false;
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.Enabled = false;
            }
            else
            {
                if (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtExchangeRate.Text = "";
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                }
                txtExchangeRate.ReadOnly = false;
                txtExchangeRate.Enabled = true;
            }

        }

        private void ChangeInvoiceToSupplier()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                hdfSupplierID.Value = "";

                txtSupplierName.ReadOnly = false;
                imgbtnSupplierName.Enabled = true;
                rqfvSupplierName.Enabled = true;
                rqfvsupplierNameDetail.Enabled = true;

                txtSupplierCode.ReadOnly = true;
                imgbtnSupplierCode.Enabled = false;
                rqvfSupplierCode.Enabled = false;
                rqfvSupplierCodeDetail.Enabled = false;

                lblSupplierName.Font.Bold = true;
                lblSupplierCode.Font.Bold = false;

            }
            else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                txtSupplierName.Text = "";

                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                rqfvSupplierName.Enabled = false;
                rqfvsupplierNameDetail.Enabled = false;

                txtSupplierCode.ReadOnly = false;
                imgbtnSupplierCode.Enabled = true;
                rqvfSupplierCode.Enabled = true;
                rqfvSupplierCodeDetail.Enabled = true;

                lblSupplierName.Font.Bold = false;
                lblSupplierCode.Font.Bold = true;
            }
            else
            {
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierName.Text = "";

                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                rqfvSupplierName.Enabled = false;
                rqfvsupplierNameDetail.Enabled = false;

                txtSupplierCode.ReadOnly = true;
                imgbtnSupplierCode.Enabled = false;
                rqvfSupplierCode.Enabled = false;
                rqfvSupplierCodeDetail.Enabled = false;

                lblSupplierName.Font.Bold = false;
                lblSupplierCode.Font.Bold = false;
            }

        }


        private void clearSearchCriteria()
        {
            //cmbReferencedocumenttype.SelectedValue = "";
            hdfRefDocNoFromID.Value = "";
            hdfRefDocFromReferenceID.Value = "";
            txtRefDocNoForm.Text = "";
            dtpRefdatefrom.SelectedDate = null;
            txtRefDocBalAmtFrom.Text = "";

            hdfRefDocNoToID.Value = "";
            hdfRefDocNoToReferenceID.Value = "";
            txtRefDocNoTo.Text = "";
            dtpRefdateto.SelectedDate = null;
            txtRefDocBalAmtTo.Text = "";
            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();

        }

        protected void cmbSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count != 0 && hdfSupplierID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }
            else
            {
                ChangeInvoiceToSupplier();
                if (cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                //clearSearchCriteria();
                ViewState["SupplierType"] = cmbSupplierType.SelectedValue;
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.LoginLanguageID, true);
            cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
            dtpNoteDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtNoteDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            cmbNoteType.SelectedValue = "12108";
            foreach (RadComboBoxItem item in cmbNoteType.Items)
            {
                if (item.Value == "12107")
                {
                    item.Enabled = false;
                }
            }
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            currencyChange();
            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            cmbSupplierType.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular));
            ChangeInvoiceToSupplier();

            //cmbStatusChanged();
            //statusChanged();;
            if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
            {
                chkAdjust.Checked = true;
            }
            else
            {
                chkAdjust.Checked = false;
            }
            Search_Default_Purpose();
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtNoteNumber, txtNoteNumber.ID, imgbtnNoteNumber.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode, txtPurposeCode.ID, imgbtnPurposeCode.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose));
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtSupplierNoteTypeCode, txtSupplierNoteTypeCode.ID, imgbtnSupplierNoteTypeCode.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType));
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPaytermCode, txtPaytermCode.ID, imgbtnPayterm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName, txtSupplierName.ID, imgbtnSupplierName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtDefaultAccount, txtDefaultAccount.ID, imgbtnDefaultAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.Ten, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplier_DebitCreditNote_Reversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode, txtPurchaseTypeGroupcode.ID, imgbtnPurchaseTypeGroup.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + ",'" + ViewState["SupplierDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Debit) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + ",'" + ViewState["SupplierDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Debit) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + ",'" + ViewState["SupplierDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + ",'" + ViewState["SupplierDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)");
        //    }

        //}


        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + ",'" + ViewState["SupplierDebitCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote + "," + 0 + ")");

                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtNoteNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "SUPPLIER DEBIT CREDIT NOTE DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.SupplierDebitCreditNote;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    {
                        // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSupplierDebitCreditNote);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, hlnkHelp);
                    Fill_Combo();
                    Set_Validator_Error_Message();

                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["SupplierDebitCreditNoteID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RowIndex"] = 0;


                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["RecordWise_Max_Amendmentno"] = 0;
                    ViewState["ConfirmationPostBack_cmbNoteType"] = false;
                    ViewState["ConfirmationPostBack_Currency"] = false;
                    ViewState["Currency"] = "";
                    ViewState["Remember_cmbNoteType"] = "";
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["Remember_OU"] = "";

                    ViewState["SupplierType"] = 0;
                    ViewState["SupplierID"] = 0;
                    ViewState["SupplierCode"] = "";
                    ViewState["Supplier"] = "";
                    ViewState["SupplierName"] = "";
                    ViewState["RecordToBeDeleted"] = false;
                    lblSupplierCode.Font.Bold = true;
                    //lblSupplierCode.Font.Italic = true;

                    Search_Default_Purpose();

                    Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                    ActivateRelatedButtons();
                    //cmbStatusChanged();
                    //statusChanged();
                    Set_Default_Value_In_Controls_As_Per_RoleType();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    //{
                    //    grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = true;
                    //    //grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_Remark1].Visible = true;
                    //}
                    //else
                    //{
                    //    grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = false;
                    //    //grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_Remark1].Visible = false;
                    //}

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, null);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                    //if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    //{
                    //    grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = true;
                    //}
                    //else
                    //{
                    //    grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = false;
                    //}
                    Setting_Focust_To_First_Possible_Control();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtNoteNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //if (varColumnUniqueName == pconst_grdAccountingInformation_GeneralLedgerAccountID && Convert.ToInt32(ViewState["ItemBaseOrNot"].ToString()) == 12102)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());

                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccount, false);
                //    }
                //}
                if (varColumnUniqueName == pconst_grdAccountingInformation_RefDocSoftwareSubComponentID)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_RefDocSoftwareSubComponentID, false);
                }
                if (varColumnUniqueName == pconst_grdAccountingInformation_RefDocNo)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_RefDocNo, false);
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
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

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"];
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
                                DataSet_Row[pconst_grdAccountingInformation_SupplierDebitCreditNoteDetailID] = 0;
                                //DataSet_Row[pconst_grdAccountingInformation_ActualRate] = grdAccountingInformation.Items[e.Item.ItemIndex][pconst_grdAccountingInformation_ActualRate].ToString();

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAccountingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAccountingInformation_Edit] = true;
                                ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountingInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString()));
                    ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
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

        protected void Setting_Focust_To_First_Possible_Control()
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && cmbNumberingSystem.SelectedValue != Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                if (dtpNoteDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
            else if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true) // Can be combined into above condition
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
            }
        }

        protected void Set_Default_Value_In_Controls_As_Per_RoleType()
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
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingSystem.Text = "";
                }
                Set_Numbering_System_ViewState();
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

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
                else
                {
                    Set_Focus_To_Next_Control(cmbNoteType);
                }
            }
            else if (sender == cmbNoteType)
            {
                if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingSystem);
                }

            }
            else if (sender == cmbNumberingSystem)
            {
                if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
            }
            else if (sender == txtNoteNumber || sender == imgbtnNoteNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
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
            //    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtNoteNumber.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
            //    }
            //}
            else if (sender == dtpNoteDate)
            {
                if (dtpNoteDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNoteDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbSupplierType);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbSupplierType);
                }
            }
            else if (sender == cmbSupplierType)
            {
                if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbSupplierType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (txtSupplierCode.Enabled && txtSupplierCode.ReadOnly == false)
                {
                    Set_Focus_To_Next_Control(txtSupplierCode);
                }
                else if (txtSupplierName.Enabled && txtSupplierName.ReadOnly == false)
                {
                    Set_Focus_To_Next_Control(txtSupplierName);
                }
            }
            else if (sender == txtSupplierCode || sender == imgbtnSupplierCode)
            {
                if (txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else if (sender == txtSupplierName || sender == imgbtnSupplierName)
            {
                if (txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
                }
            }
            else if (sender == txtSupplierNoteTypeCode || sender == imgbtnSupplierNoteTypeCode)
            {
                if (txtSupplierNoteTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierNoteTypeCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCurrency);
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
            else if (sender == cmbCurrency)
            {

                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.ReadOnly == false && txtExchangeRate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtBasicAmount.Text.Trim() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbReferencedocumenttype);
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
            else if (sender == txtRefDocNoForm || sender == imgbtnRefDocNoForm)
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
            else if (sender == txtRefDocNoTo || sender == imgbtnRefDocNoTo)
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
            else if (sender == dtpReversalDate)
            {
                if (dtpReversalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalRemark);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
            else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblNoteNumber.Font.Bold = true;
                lblNoteNumber.Font.Italic = true;
                rqfvNoteNumber.Enabled = true;
                //Set_Focus_To_Next_Control(cmbStatus);
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                lblNoteNumber.Font.Bold = false;
                lblNoteNumber.Font.Italic = false;
                rqfvNoteNumber.Enabled = false;
                //Set_Focus_To_Next_Control(cmbStatus);
            }
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
        }

        #endregion


        #region BTN CLICK

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSupplier_Debit_Credit_Note.rpt"));
                if (objWS_Report.Supplier_Debit_Credit_Note(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    return;
                }

            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                btnCalculate_Click(sender, e);
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    //if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    // {
                    //btnCalculate_Click(sender, e);
                    int varSupplierDebitCreditNoteID = 0;
                    int varError_Number = 0;
                    //switch (Convert.ToByte(cmbStatus.SelectedValue))
                    //{
                    //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                    //{
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        varError_Number = Update_Record(true, sender);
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
                        varError_Number = Insert_Record(true, out varSupplierDebitCreditNoteID, sender);
                    }
                    // }
                    // break;
                    //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                    //    {
                    //        //Authorize_Record();
                    //        Update_Record(true, sender);
                    //        if (varError_Number == 0)
                    //        {
                    //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    //        }
                    //        else
                    //        {
                    //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    //        }
                    //    }
                    //    break;

                    //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                    //    {
                    //        Reverse_Record(sender);
                    //    }
                    //    break;

                    //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                    //    {
                    //        Cancel_Record(sender);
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
                else
                {
                    return;
                }
            }
            //}
        }

        #region save related events....

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, out int varSupplierDebitCreditNoteID, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varTransactionnumberout = "";
            varSupplierDebitCreditNoteID = 0;

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.PM_acc_tsupplierdebitcreditnote_Insert(
                    BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    1,
                    Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtNoteNumber.Text.Trim(), Convert.ToDateTime(dtpNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToBoolean(chkAdjust.Checked),
                    txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                    Convert.ToInt32(hdfSupplierNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierNoteTypeID.Value),
                    Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    txtSupplierName.Text.Trim(),
                    txtSupplierNoteNumber.Text.Trim(),
                    Convert.ToDateTime(dtpSupplierNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierNoteDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                    Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                    //Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    //Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                    //Convert.ToByte(cmbRounfoffto.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRounfoffto.SelectedValue),
                    txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text.Trim())),
                    (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? "0" : hdfPurchaseTypeGroupID.Value),
                     Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text), Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                     Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text), Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                    (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet),
                    (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Copy()),
                    ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Copy()),
                    out varTransactionnumberout);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["SupplierDebitCreditNoteNo"] = varTransactionnumberout;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);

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
                varError_Number = objWS_Account.PM_acc_tsupplierdebitcreditnote_Update(
                    BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]),
                    Convert.ToInt32(ViewState["ReferenceID"]),
                    //Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    1,
                    txtNoteNumber.Text.Trim(), Convert.ToDateTime(dtpNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                    Convert.ToInt32(hdfSupplierNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierNoteTypeID.Value),
                    Convert.ToBoolean(chkAdjust.Checked),
                    Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    txtSupplierName.Text.Trim(),
                    txtSupplierNoteNumber.Text.Trim(),
                    Convert.ToDateTime(dtpSupplierNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierNoteDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                    Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                    Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text.Trim())),
                    txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (bool)ViewState["RecordToBeDeleted"], Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? "0" : hdfPurchaseTypeGroupID.Value),
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text), Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                     Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text), Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text), (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet),

                    (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Copy()),
                    ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Copy()), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue));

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
                        //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                        btnSearch_Click(null, null);
                        Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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

        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplier_DebitCreditNote_Reversal, 0, Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] as DataSet).Copy()));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblMessage.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        //#endregion

        //#region Hold_Record

        //protected void Hold_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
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

        //#region Cancel_Record

        //protected void Cancel_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        //#region Release_Record

        //protected void Release_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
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
        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                //if (cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbReferencedocumenttype.SelectedValue == "")
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                //    return;
                //}
                //if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                //    return;
                //}
                //if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                //    return;
                //}
                //if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfSupplierID.Value == "")
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                //    return;
                //}
                //if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                //}
                if ((txtRefDocNoForm.Text != "") || (txtSupplierinvno.Text != ""))
                {
                    if (Convert.ToBoolean(ViewState["RecordToBeDeleted"]) == true)
                    {
                        Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet) == null ? null : (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet));
                        ViewState["Set_Edit_Delete_Column"] = true;
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, (byte)BL_Common.Common.Enum_SituationID.One, (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet) == null ? null : (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet));
                        Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, true, Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                        ViewState["Set_Edit_Delete_Column"] = true;

                        for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
                        {
                            (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = "0";
                        }

                        if ((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            ajxmngr.Alert("No Record(s) Found.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Provide Voucher No. OR Supplier inv. no. !!!");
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

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        btnCalculate_Click(null, null);
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            //btnCalculate_Click(sender, e);
        //            int varError_Number = 0;
        //            int varSupplierDebitCreditNoteID = 0;
        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(true, sender);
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
        //                        varError_Number = Insert_Record(true, out varSupplierDebitCreditNoteID, sender);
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
                    SearchResult = objWS_Account.PM_acc_tsupplierdebitcreditnote_Search(Convert.ToInt32(objLogin_Information.LoginCompanyID),
                        Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID),
                        0,
                        objLogin_Information.LoginReferenceID,
                        0,
                        0,
                        0,
                        txtNoteNumber.Text.Trim(),
                        objLogin_Information.NullDate, "",
                        objLogin_Information.NullDate, txtReversalNumber.Text.Trim(),
                        objLogin_Information.NullDate,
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
                    SearchResult = objWS_Account.PM_acc_tsupplierdebitcreditnote_Search(
                         objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                         0,
                         objLogin_Information.LoginReferenceID, 0,//Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                         Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue),
                         Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                         txtNoteNumber.Text.Trim(), Convert.ToDateTime(dtpNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))),
                         txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                         txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                         Convert.ToInt32(hdfPurposeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurposeID.Value),
                         Convert.ToInt32(hdfSupplierNoteTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierNoteTypeID.Value),
                         Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                         Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                         txtSupplierName.Text.Trim(),
                         txtSupplierNoteNumber.Text.Trim(),
                         Convert.ToDateTime(dtpSupplierNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpSupplierNoteDate.SelectedDate.ToString()))),
                         Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                         Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value),
                         //Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                         //Convert.ToByte(cmbRounfoffto.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRounfoffto.SelectedValue),
                         //Convert.ToByte(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                         txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] = Sql_MyDataSet;
                    Session["PM_ACC_TSupplierDebitCreditNote_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, true, Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
                Setting_Focust_To_First_Possible_Control();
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_ACC_TSupplierDebitCreditNote_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region CMB....
        //protected void cmbStatusChanged() 
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        lblReversalDate.Font.Bold = true;
        //        rqfvReversalDate.Enabled = true;
        //    }
        //    else
        //    {
        //        lblReversalDate.Font.Bold = false;
        //        rqfvReversalDate.Enabled = false;
        //    }
        //    btnLanguage_Top.Attributes.Remove("onclick");
        //    btnLanguage.Attributes.Remove("onclick");
        //    
        //}
        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //cmbStatusChanged();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //statusChanged();;

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                //{
                //    dtpReversalDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                //}
            }

            //Set_Focus_To_Next_Control(cmbStatus);
        }


        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbNumberingSystem.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdAccountingInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Currency"] = true;
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.Enabled = false;
            }
            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.Enabled = false;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpNoteDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
                txtExchangeRate.Enabled = true;
            }
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            Set_Focus_To_Next_Control(cmbCurrency);

        }

        #endregion

        #region lnkbtn Events......

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region grdAccountingInformation

        protected void grdAccountingInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountingInformation, (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail], pconst_grdAccountingInformation_Edit, pconst_grdAccountingInformation_Delete, i);
                    //for (int j = 0; j < (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_RefDocDate].Controls.Count); j++)
                    //{
                    //    if ((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_RefDocDate].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_RefDocDate].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_RefDocDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_RefDocDate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }
                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAccountingInformation, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_RefDocAmount, pconst_grdAccountingInformation_RefDocBalanceAmount, pconst_grdAccountingInformation_RefDocDate, pconst_grdAccountingInformation_CreationDate, pconst_grdAccountingInformation_ModificationDate);
        }

        protected void grdAccountingInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountingInformation.DataSource = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"];
            }
        }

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

                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Enabled = false;
                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (hdfPurchaseTypeGroupID.Value == "0")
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

                if ((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote))
                {
                    //(item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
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
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && hdfDefaultAccounID.Value != "")
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = hdfDefaultAccounID.Value;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = txtDefaultAccount.Text.Trim();
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = txtDefaultAccountDescription.Text.Trim();
                    //(item[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(hdfAllowOtherCurrency.Value == "" ? "false" : hdfAllowOtherCurrency.Value);
                }
                //(item[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text)).ToShortDateString());
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdAccountingInformation, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_RefDocAmount, pconst_grdAccountingInformation_RefDocBalanceAmount, pconst_grdAccountingInformation_CreationDate, pconst_grdAccountingInformation_ModificationDate);
                ViewState["RowIndex"] = grdAccountingInformation.Items.Count;
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdAccountingInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        protected void grdAccountingInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAccountingInformation_Row"] = e;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdAccountingInformation, pconst_grdAccountingInformation_Amount);
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, "", 0, "");
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountCode].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtRefDocNo_TextChanged);
                }

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbRefDocSoftwareSubComponent_SelectedIndexChanged);
            }
        }

        protected void grdAccountingInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = null;
                ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail_Original"] as DataSet).Copy();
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
                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        e.Canceled = true;
                    }
                    else if (cmbNoteType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNoteType.SelectedValue == "")
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                        e.Canceled = true;
                        return;
                    }
                    else if ((cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                        e.Canceled = true;
                    }
                    else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && (txtSupplierName.Text.Trim() == ""))
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                        e.Canceled = true;

                    }
                    else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && (hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                        e.Canceled = true;

                    }
                    else if (grdAccountingInformation.EditItems.Count != 0 || grdAccountingInformation.MasterTableView.IsItemInserted == true)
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
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"];
                ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdAccountingInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varTotalNetAmount = 0;
            if ((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdAccountingInformation_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdAccountingInformation_TotalAmount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdAccountingInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                //txtGrossAmount.Text = varTotalNetAmount.ToString();
                // txtNetAmount.Text = (varTotalNetAmount + (Convert.ToDouble(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text))).ToString();
                txtNetAmount.Text = (
                                (
                                Convert.ToDecimal(varTotalNetAmount) +
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                ) +
                                 (
                                 Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                ).ToString();
                ViewState["TotalAmount"] = varTotalAmount;
                txtCreditbaseamount.Text = txtNetAmount.Text;
            }
            txtDebitBaseamount.Text = Convert.ToString(ViewState["TotalAmount"]);
        }

        protected void txtRefDocNoForm_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoForm.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
                return;
            }
            else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoForm.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                return;
            }
            else if ((cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))) && (txtSupplierName.Text == ""))
            {
                txtRefDocNoForm.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                return;
            }
            else if ((cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))) && (hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                txtRefDocNoForm.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                else
                    dtpRefdatefrom.SelectedDate = null;
                txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();

            }
            //else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

            //    hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
            //    hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        txtRefdatefrom.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        txtRefdatefrom.Text = "";
            //    txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
            //    //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();

            //}
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, 0, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
                hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdatefrom.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                else
                    dtpRefdatefrom.SelectedDate = null;
                txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();
            }
            //else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            //    hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
            //    hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        txtRefdatefrom.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        txtRefdatefrom.Text = "";
            //    txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
            //    //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();
            //}
            //else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            //    hdfRefDocNoFromID.Value = My_DataRow["ID"].ToString();
            //    hdfRefDocFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtRefDocNoForm.Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        txtRefdatefrom.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        txtRefdatefrom.Text = "";
            //    txtRefDocBalAmtFrom.Text = My_DataRow["BalanceAmount"].ToString();
            //    //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();
            //}
            ViewState["ImageButtonClicked"] = false;

            if (txtRefDocNoForm.Text == "")
            {
                txtNetAmount.Text = "";
                txtTCDAmount.Text = "";
                txtGrossAmount.Text = "";
                txtDiscount.Text = "";

            }
            if (hdfRefDocNoFromID.Value == "")
            {
                Set_Focus_To_Next_Control(txtRefDocNoForm);
            }
            else
            {
                Set_Focus_To_Next_Control(btnGetDetails);
            }
        }

        protected void txtRefDocNoTo_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            if (cmbReferencedocumenttype.SelectedValue == "" || cmbReferencedocumenttype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoTo.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReferencedocumenttype);
            }
            else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNoTo.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                return;
            }
            else if ((cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))) && (txtSupplierName.Text == ""))
            {
                txtRefDocNoTo.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                return;
            }
            else if ((cmbSupplierType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))) && (hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                txtRefDocNoTo.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }
            //else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoTo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

            //    hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
            //    hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        txtRefdateto.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        txtRefdateto.Text = "";
            //    txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
            //    //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();

            //}
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoTo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoTo.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                else
                    dtpRefdateto.SelectedDate = null;
                txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();

            }
            else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoTo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoTo.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, 0, txtRefDocNoTo.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
                hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    dtpRefdateto.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                else
                    dtpRefdateto.SelectedDate = null;
                txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
                //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();
            }
            //else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            //    hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
            //    hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        txtRefdateto.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        txtRefdateto.Text = "";
            //    txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
            //    //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();
            //}
            //else if (Convert.ToInt16(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            //    hdfRefDocNoToID.Value = My_DataRow["ID"].ToString();
            //    hdfRefDocNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            //    txtRefDocNoTo.Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        txtRefdateto.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        txtRefdateto.Text = "";
            //    txtRefDocBalAmtTo.Text = My_DataRow["BalanceAmount"].ToString();
            //    //(varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["TransactionNumber"].ToString();
            //}
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtRefDocNoTo);

        }

        protected void cmbRefDocSoftwareSubComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (Convert.ToInt16((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)))
                {
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (item[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                }
                else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased)))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                }
                else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice)))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                }
                else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);

                }
                //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, ((varGridEditableItem as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                //}
                //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
                //{
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, ((varGridEditableItem as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                //}
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
            }
            else
            {
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox);

            }

        }

        #endregion

        #region txt change

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdAccountingInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //}
                //else
                //{
                //    txtNumberingSystem.Text = "";
                //}
                //Set_Numbering_System_ViewState();
                //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //    //cmbPayMode.Enabled = true;
                //}
                //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //    //cmbPayMode.Enabled = false;
                //}


                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

                }
                else
                {
                    txtNumberingSystem.Text = "";
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    //Set_Focus_To_Next_Control(sender as Control);
                    //Set_Focus_To_Next_Control();
                }
                //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), objLogin_Information.LoginLanguageID, true);
                ViewState["Remember_cmbNoteType"] = cmbNoteType.SelectedValue;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingSystem.Text = "";
            }

            if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
            {
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";

                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                currencyChange();
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, (sender as Control).ID, true);
            }


            // Set_Numbering_System_ViewState();
            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD,
                "",//txtGroupTCDCode.Text.Trim()
                 false, Convert.ToBoolean(ViewState["ImageButtonClicked"]),
                  "",//txtGroupTCDCode.ID, 
                  out My_DataRow);

            ViewState["ImageButtonClicked"] = false;



            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtDefaultAccount_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtDefaultAccount.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultAccount.ID, out My_DataRow, objLogin_Information.LoginCompanyID, txtDefaultAccount.Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);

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

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            byte varAccoutDefinitionUsageTypeID = 0;

            if (cmbNoteType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            {
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Revenue);
            }
            else if (cmbNoteType.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            {
                varAccoutDefinitionUsageTypeID = Convert.ToByte(BL_Common.Common.Enum_Acc_MAccountGroup.Expense);
            }
            else
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                return;
            }

            /*Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, 
            BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, 
            (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), 
            false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), 
            out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 
            0, 0, 0, varAccoutDefinitionUsageTypeID, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);*/

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);

            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
            }

        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            //**** Call Reference_QuickSearch ***
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            if (((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox);
            }
            if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0,Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased) , BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (sender as TextBox).Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                else
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["BalanceAmount"].ToString());

            }
            else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased)))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (sender as TextBox).Text.Trim(), false, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (sender as TextBox).Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                else
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["BalanceAmount"].ToString());

            }
            else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, 0, txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), true, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                else
                    (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["Amount"].ToString());
                (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["BalanceAmount"].ToString());
            }
            //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            //{

            //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoForm.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNoForm.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue), txtRefDocNoForm.Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, (sender as TextBox).Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["Amount"].ToString();
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["BalanceAmount"].ToString();
            //}
            //else if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            //{
            //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationID, 0, 0, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, (sender as TextBox).Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, (sender as TextBox).Text.Trim(), Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
            //    if (My_DataRow["TransactionDate"].ToString() != "")
            //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
            //    else
            //        (varGridEditableItem[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker).SelectedDate = null;
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["Amount"].ToString();
            //    (varGridEditableItem[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = My_DataRow["BalanceAmount"].ToString();
            //}
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text != "")
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox);
            else
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);

        }

        protected void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            //if (grdAccountingInformation.Items.Count != 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_RefDocName"] = true;
            //    return;
            //}
            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
                txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                //Set_Focus_To_Next_Control(txtSupplierName);
                ViewState["SupplierName"] = txtSupplierName.Text.ToString();
                ViewState["ImageButtonClicked"] = false;
                //clearSearchCriteria();
                if (txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSupplierName);
                }
            }
            else
            {
                txtSupplierName.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtNoteNumber.Text.Trim(), true, true, txtNoteNumber.ID, out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Reverse, 0, 0, txtReversalNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Ten);
            hdfSupplierDrCrNoteID.Value = My_DataRow["ID"].ToString();
            txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {

                ViewState["Search_From_TextChange"] = true;
                txtNoteNumber.Text = "";
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
            ViewState["ImageButtonClicked"] = false;
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if (grdAccountingInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocCode"] = true;
                return;
            }
            if (hdfOrganizationUnitID.Value != "")
            {
                if ((cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
                    ViewState["ImageButtonClicked"] = false;
                    hdfSupplierID.Value = My_DataRow["ID"].ToString();
                    txtSupplierCode.Text = My_DataRow["Code"].ToString();
                    txtSupplierDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["SupplierID"] = hdfSupplierID.Value;
                    ViewState["SupplierCode"] = txtSupplierCode.Text;
                    ViewState["Supplier"] = txtSupplierDescription.Text;
                    cmbCurrency.Enabled = false;
                    //clearSearchCriteria();
                    if (hdfSupplierID.Value == "")
                    {
                        cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                        cmbCurrency.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                    else
                    {
                        if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
                        {
                            hdfSupplierID.Value = "";
                            txtSupplierCode.Text = "";
                            txtSupplierDescription.Text = "";
                            cmbCurrency.SelectedValue = "0";


                            ajxmngr.Alert("Supplier is Deactivate");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            return;
                        }
                        cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                        Set_Focus_To_Next_Control(txtSupplierCode);
                    }
                }
                else
                {
                    txtSupplierCode.Text = "";
                    ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
            }
            else
            {
                txtSupplierCode.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtPurposeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurposeCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose, txtPurposeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPurposeCode.Text.Trim(), Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurposeCode.Text.Trim(), out My_DataRow,
            //      (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_Purpose,
            //       1, 1, 0, (sender as TextBox).Text.ToString(), 0, 1,
            //       BL_Common.Common.Enum_SituationID.One);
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
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void txtSupplierNoteTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtSupplierNoteTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierNoteTypeCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.SupplierDebitCreditNote_SupplierNoteType, txtSupplierNoteTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtSupplierNoteTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierNoteTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfSupplierNoteTypeID.Value = My_DataRow["ID"].ToString();
            txtSupplierNoteTypeCode.Text = My_DataRow["Code"].ToString();
            txtSupplierNoteTypeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfSupplierNoteTypeID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierNoteTypeCode);
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void txtPaytermCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPaytermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaytermCode.ID, out My_DataRow, 0, 0, txtPaytermCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue), BL_Common.Common.Enum_Common_Status.Activate, true, false, false, true, BL_Common.Common.Enum_SituationID.None);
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
                Set_Focus_To_Next_Control(txtPaytermCode);
            }
        }

        #endregion
        protected void txtPurchaseTypeGroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, true, true);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));

            hdfPurchaseTypeGroupID.Value = My_DataRow["ID"].ToString();
            txtPurchaseTypeGroupcode.Text = My_DataRow["Code"].ToString();
            txtPurchaseTypeGroup.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierNoteNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
            }

        }
        protected void imgbtnPurchaseTypeGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseTypeGroupcode_TextChanged(sender, e);
        }
        #region Imgbtn click

        protected void imgbtnNoteNumber_click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtNoteNumber.Text.Trim(), true, true, txtNoteNumber.ID, out My_DataRow);



            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                hdfSupplierDrCrNoteID.Value = My_DataRow["ID"].ToString();
                txtNoteNumber.Text = My_DataRow["Transactionnumber"].ToString();
                dtpNoteDate.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                txtReversalNumber.Text = "";
                btnSearch_Click(sender, e);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoteNumber);
            }


        }

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnPurposeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurposeCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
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

        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierName_TextChanged(sender, e);
        }

        protected void imgbtnSupplierNoteTypeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierNoteTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnPayterm_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPaytermCode_TextChanged(sender, e);
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingSystem.Items.Count == 1 && cmbNumberingSystem.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }
        #endregion

        #region btnrdwinClose & btnSearchComponentID........

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["SearchComponentButtonClicked"] = true;
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] != grdInvoiceTCD.ID)
                {
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                    {

                        txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox), e);

                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue))
                    {
                        txtRefDocNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), e);
                    }
                    else if (Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased) || Convert.ToInt16(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))
                    {
                        if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
                        {
                            txtRefDocNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), (ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);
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
                                txtNoteNumber.Text = ViewState["SupplierDebitCreditNoteNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SupplierDebitCreditNoteNo"];
                                }
                            }
                            ViewState["SupplierDebitCreditNoteNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_NoteType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                            }
                            else
                            {
                                cmbNoteType.SelectedValue = ViewState["NoteType"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNoteType);
                            }
                            ViewState["ConfirmationPostBack_NoteType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNoteType.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                //hdfSupplierID.Value = "";
                                //txtSupplierCode.Text = "";
                                //txtSupplierDescription.Text = "";
                                //txtSupplierName.Text = "";
                                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                ChangeInvoiceToSupplier();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                                ViewState["SupplierType"] = cmbSupplierType.SelectedValue;
                                Set_Focus_To_Next_Control(cmbSupplierType);
                            }
                            else
                            {
                                cmbSupplierType.SelectedValue = ViewState["SupplierType"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                            }
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbSupplierType.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                //hdfSupplierID.Value = "";
                                //txtSupplierCode.Text = "";
                                //txtSupplierDescription.Text = "";
                                ////txtSupplierName.Text = "";
                                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                ////SetSupplierControl();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                                txtSupplierCode_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            }
                            else
                            {
                                hdfSupplierID.Value = ViewState["SupplierID"].ToString();
                                txtSupplierCode.Text = ViewState["SupplierCode"].ToString();
                                txtSupplierDescription.Text = ViewState["Supplier"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            }
                            ViewState["ConfirmationPostBack_RefDocCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocName"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                //hdfSupplierID.Value = "";
                                //txtSupplierCode.Text = "";
                                //txtSupplierDescription.Text = "";
                                //txtSupplierName.Text = "";
                                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                //SetSupplierControl();
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                                txtSupplierName_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                            }
                            else
                            {
                                txtSupplierName.Text = ViewState["SupplierName"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                            }
                            ViewState["ConfirmationPostBack_RefDocName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierName.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, (byte)BL_Common.Common.Enum_SituationID.None, null);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                                currencyChange();
                                ViewState["Currency"] = cmbCurrency.SelectedValue;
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
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote:
                                        {
                                            if (varSearchComponent[2].ToString() == txtNoteNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierDrCrNoteID);
                                                varControlArrayList.Add(hdfSupplierDrCrNoteRefID);
                                                varControlArrayList.Add(txtNoteNumber);
                                                varControlArrayList.Add(dtpNoteDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                if (txtNoteNumber.Text != "")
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
                                            else if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierDrCrNoteID);
                                                //varControlArrayList.Add(hdfSundryReceiptRefer);
                                                varControlArrayList.Add(txtReversalNumber);
                                                //varControlArrayList.Add(txtNoteDate);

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
                                            else if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_RefDocNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSearchComponent.Value = "";
                                                }
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox));
                                                }
                                                Session["grdAccountingInformation_Row"] = null;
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                    }
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                                            if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierID);
                                                varControlArrayList.Add(txtSupplierCode);
                                                varControlArrayList.Add(txtSupplierDescription);
                                                varControlArrayList.Add(cmbCurrency);
                                                ViewState["SupplierID"] = hdfSupplierID.Value;
                                                ViewState["SupplierCode"] = txtSupplierCode.Text;
                                                ViewState["Supplier"] = txtSupplierDescription.Text;
                                                cmbCurrency.Enabled = false;
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_13, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                if (hdfSupplierID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                }
                                                else
                                                {
                                                    if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
                                                    {
                                                        hdfSupplierID.Value = "";
                                                        txtSupplierCode.Text = "";
                                                        txtSupplierDescription.Text = "";
                                                        cmbCurrency.SelectedValue = "0";

                                                        ajxmngr.Alert("Supplier is Deactivate");
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                        return;
                                                    }
                                                    Set_Focus_To_Next_Control(txtSupplierCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtSupplierName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSupplierName);

                                                ViewState["SupplierName"] = txtSupplierName.Text;

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                if (txtSupplierName.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtSupplierName);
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

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                if (hdfPaytermID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtPaytermCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPurchaseTypeGroupcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPurchaseTypeGroupID);
                                                varControlArrayList.Add(txtPurchaseTypeGroupcode);
                                                varControlArrayList.Add(txtPurchaseTypeGroup);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfPurchaseTypeGroupID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierNoteNumber);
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

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);

                                                if (hdfPurposeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurposeCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtPurposeCode);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtSupplierNoteTypeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierNoteTypeID);
                                                varControlArrayList.Add(txtSupplierNoteTypeCode);
                                                varControlArrayList.Add(txtSupplierNoteTypeDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                if (hdfSupplierNoteTypeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierNoteTypeCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtSupplierNoteTypeCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDefaultAccount.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDefaultAccounID);
                                                varControlArrayList.Add(txtDefaultAccount);
                                                varControlArrayList.Add(txtDefaultAccountDescription);
                                                varControlArrayList.Add(hdfAllowOtherCurrency);

                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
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
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID, false);
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_GeneralLedgerAccountCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                }
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox);
                                                }
                                                else
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));

                                                }
                                                Session["grdAccountingInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased:
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);

                                                //Set_Focus_To_Next_Control(txtRefDocNoForm);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }

                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);

                                                Set_Focus_To_Next_Control(txtRefDocNoTo);
                                            }

                                            else if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_RefDocNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSearchComponent.Value = "";
                                                }
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox));
                                                }
                                                Session["grdAccountingInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                                        {

                                            if (varSearchComponent[2].ToString() == txtRefDocNoForm.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoFromID);
                                                varControlArrayList.Add(hdfRefDocFromReferenceID);
                                                varControlArrayList.Add(txtRefDocNoForm);
                                                varControlArrayList.Add(dtpRefdatefrom);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);

                                                Set_Focus_To_Next_Control(txtRefDocNoForm);

                                            }

                                            else if (varSearchComponent[2].ToString() == txtRefDocNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocNoToID);
                                                varControlArrayList.Add(hdfRefDocNoToReferenceID);
                                                varControlArrayList.Add(txtRefDocNoTo);
                                                varControlArrayList.Add(dtpRefdateto);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtRefDocBalAmtTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);

                                                Set_Focus_To_Next_Control(txtRefDocNoTo);
                                            }


                                            else if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_RefDocNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocAmount].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_12, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSearchComponent.Value = "";

                                                    //((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocDate].Controls[0] as RadDatePicker).Enabled = false;

                                                }
                                                if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox));
                                                }
                                                Session["grdAccountingInformation_Row"] = null;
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
        #endregion


        protected void dsRefDocSoftwareSubComponentID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, objLogin_Information.LoginLanguageID, true);
        }

        protected void cmbNoteType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_NoteType"] = true;
                return;
            }
            else
            {
                ViewState["NoteType"] = cmbNoteType.SelectedValue;
            }
            Set_Focus_To_Next_Control(cmbNoteType);
        }

        protected void cmbReferenceDocumentType_SelectedIndexChanged(object sender, EventArgs e)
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
            txtDefaultAccountDescription.Text = "";
            hdfAllowOtherCurrency.Value = "";

            Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise();
            Set_Focus_To_Next_Control(cmbReferencedocumenttype);
        }

        private void Set_Atribute_For_Search_Component_And_Link_Window_RefDocWise()
        {

            //if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote)))
            //{
            //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            //}
            //else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote)))
            //{
            //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (varGridEditableItem[pconst_grdAccountingInformation_RefDocNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_RefDocNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, varGridEditableItem.ItemIndex, grdAccountingInformation.ID);
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");

            //}
            //else
            if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if (cmbReferencedocumenttype.SelectedValue == Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice)))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
            else if ((cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoForm, txtRefDocNoForm.ID, imgbtnRefDocNoForm.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtRefDocNoTo, txtRefDocNoTo.ID, imgbtnRefDocNoTo.ID, "", 0, "");
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        // case when payment to custmomer

        protected void lnkbtnCostCenter_Click(object sender, EventArgs e)
        {

            if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                return;
            }
            if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfSupplierID.Value == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }
            if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                return;
            }

            if (txtBasicAmount.Text == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBasicAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(-1," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + "," + Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtSupplierCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtSupplierDescription.Text.Trim() == "" ? txtSupplierName.Text.Trim() : txtSupplierDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtBasicAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBasicAmount.Text.Trim())) + "',0,false)", true);
        }

        // case when payment to others
        // cost center related code......

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAccountID, varSupplierDebitCreditNoteDetailID;
            decimal varAmount;

            varAccountID = Convert.ToInt32((item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text));
            varSupplierDebitCreditNoteDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_SupplierDebitCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_SupplierDebitCreditNoteDetailID].Controls[0] as RadNumericTextBox).Text);

            if (varAccountID == 0)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());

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
                ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote) + "," + Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varSupplierDebitCreditNoteDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "',0,false)", true);
        }
        //>>>>>>.

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtNoteDate.ID)
        //    {
        //        calNoteDate.VisibleDate = varDate;
        //        calNoteDate.SelectedDate = varDate;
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
        //    else if ((sender as TextBox).ID == txtSupplierNoteDate.ID)
        //    {
        //        calSupplierNoteDate.VisibleDate = varDate;
        //        calSupplierNoteDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefdatefrom.ID)
        //    {
        //        calRefdatefrom.VisibleDate = varDate;
        //        calRefdatefrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefdateto.ID)
        //    {
        //        calRefdateto.VisibleDate = varDate;
        //        calRefdateto.SelectedDate = varDate;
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
                    //Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch (Exception ex)
            {
                (sender as TextBox).Text = "";
                ajxmngr.Alert(ex.Message);
                //
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calNoteDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calNoteDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtNoteDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calSupplierNoteDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceSupplierNoteDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calSupplierNoteDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtSupplierNoteDate);
        //}

        //protected void calRefdatefrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdatefrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdatefrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefdatefrom);
        //}

        //protected void calRefdateto_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefdateto.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calRefdateto.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRefdateto);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}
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
        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }
        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD,
                pconst_grdInvoiceTCD_Percentage,
                pconst_grdInvoiceTCD_Amount);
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
                ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = null;
                ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"];
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"];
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
                                ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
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
                                ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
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
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            if ((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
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
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
                                    (

                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                txtCreditbaseamount.Text = txtNetAmount.Text;
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;

                }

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
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                //ViewState["Set_Edit_Delete_Column"] = true;
                grdAccountingInformation.Rebind();
                return;
            }

            //if (hdfGroupTCDID.Value != "")
            //{
            //    if (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] == null || (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
            //    {
            //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]));
            //    }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[0], null, null, true);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet),
                    Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
                    Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
            }
            // }
            //else
            //{
            //    txtNetAmount.Text = (
            //                         (
            //                         Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
            //                         Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
            //                         Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
            //                         ) +
            //                          (
            //                          Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
            //                         ).ToString();

            //}
            objWS_General.Dispose();
        }
        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                {
                    //double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdItemInformation_Amount]);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_TCDAmount] = Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text));//((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdItemInformation_TCAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdItemInformation_Discount] = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i][pconst_grdAccountingInformation_Edit] = true;
                }
            }

            ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] = SQL_MyDataSet_Detail_Information;
        }
        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool btnGetdetail, int varSupplierDebitCreditNoteTCDID, int varReferencedocumenttype)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, btnGetdetail, varSupplierDebitCreditNoteTCDID, varReferencedocumenttype) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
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
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, bool btnGetdetail, int varSupplierDebitCreditNoteTCDID, int varReferencedocumenttype)//,bool varfromGetDetail
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //short varReferencedocumenttype =  Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceTCD);
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierDebitCreditNoteTCDID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, 0, 0, 0,
                    objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                if (btnGetdetail == true && varReferencedocumenttype == 12044)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice,
                   varSupplierDebitCreditNoteTCDID, Convert.ToInt32(ViewState["RefDocReferenceID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                if (btnGetdetail == true && varReferencedocumenttype == 12009)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice,
                   varSupplierDebitCreditNoteTCDID, Convert.ToInt32(ViewState["RefDocReferenceID"]),
                    0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (btnGetdetail == false)
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote,
                    Convert.ToInt32(ViewState["SupplierDebitCreditNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                   0,
                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Invoice_TCD()
        {
            if (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] != null)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }

                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet_SupplierDebitCreditNote"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                     ) +
                                      (
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                    txtCreditbaseamount.Text = txtNetAmount.Text;
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, false, Convert.ToInt32(ViewState["SupplierDebitCreditNoteTCDID"]), Convert.ToInt16(cmbReferencedocumenttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferencedocumenttype.SelectedValue));
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                    txtCreditbaseamount.Text = "";
                }
                grdInvoiceTCD.Rebind();
                objWS_General.Dispose();
            }
        }
        #region Delete_From_DataSet
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter].Delete();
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
            objWS_Account = new WS_DentaSoft.WS_Account();
            byte varReturnValue1 = 0; string varErrormessage = "";
            for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
            {
                varErrormessage = objWS_Account.PM_ACC_TSupplierDebitCreditNote_SavingValidations_Detail_Delete(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpNoteDate.SelectedDate.ToString())), Convert.ToInt16(cmbNoteType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNoteType.SelectedValue), Convert.ToInt16((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocSoftwareSubComponentID"]), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocID"]), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocReferenceID"]), Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["RefDocAmount"]), Convert.ToDecimal((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["Amount"]), Convert.ToInt16(cmbNoteType.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32((ViewState["PM_ACC_TSupplierDebitCreditNoteDetail"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNoteDetail].Rows[i]["GeneralLedgerAccountID"]), objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                if (varErrormessage != "")
                {
                    ajxmngr.Alert(varErrormessage);
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                    return;
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                    //    {
                    //        ajxmngr.Alert((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                    //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_RefDocNo, true);
                    //        return;
                    //    }
                }
            }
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows.Count;
                    int varSundryReceiptID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["SupplierDebitCreditNoteID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierDebitCreditNote].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PM_acc_tsupplierdebitcreditnote_Delete(varSundryReceiptID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PM_ACC_TSupplierDebitCreditNote_DataSet"] = Sql_MyDataSet;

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
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            Sql_MyDataSet.RejectChanges();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    throw ex;
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }

            }
        }
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, txtNoteNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplier_DebitCreditNote_Reversal);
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

        protected void dtpNoteDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Check for Lock setup
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page_Locking_Setup();
            //
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpNoteDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote), Convert.ToInt32(objLogin_Information.LoginUserID), dtpNoteDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TSupplierDebitCreditNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

    }
}

