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
    public partial class pg_pm_acc_TInvoicePayment : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_TInvoicePayment = 0;
        const byte pconstDataSet_Table_TInvoicePaymentDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdInvoiceDetail_Select = "Select";
        const string pconst_grdInvoiceDetail_InvoicePaymentDetailID = "InvoicePaymentDetailID";
        const string pconst_grdInvoiceDetail_ReferenceID = "ReferenceID";
        const string pconst_grdInvoiceDetail_InvoicePaymentID = "InvoicePaymentID";
        const string pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdInvoiceDetail_RefDocID = "RefDocID";
        const string pconst_grdInvoiceDetail_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdInvoiceDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdInvoiceDetail_RefDocNo = "RefDocNo";
        const string pconst_grdInvoiceDetail_RefDocDate = "RefDocDate";
        const string pconst_grdInvoiceDetail_RefDocDueDate = "RefDocDueDate";
        const string pconst_grdInvoiceDetail_PartyInvoiceNo = "PartyInvoiceNo";
        const string pconst_grdInvoiceDetail_RefDocAmount = "RefDocAmount";
        const string pconst_grdInvoiceDetail_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdInvoiceDetail_Amount = "Amount";
        const string pconst_grdInvoiceDetail_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdInvoiceDetail_AdjustedAmount = "AdjustedAmount";
        const string pconst_grdInvoiceDetail_TotalBillDiscountAmount = "TotalBillDiscountAmount";
        const string pconst_grdInvoiceDetail_EmployeeEarningAccountDefinationID = "EmployeeEarningAccountDefinationID";

        const string pconst_grdInvoiceDetail_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdInvoiceDetail_DistributionChannelID = "DistributionChannelID";
        const string pconst_grdInvoiceDetail_ContractTypeAccountDefinationID = "ContractTypeAccountDefinationID";
        const string pconst_grdInvoiceDetail_EmployeeID = "EmployeeID";

        const string pconst_grdInvoiceDetail_Remark = "Remark";
        const string pconst_grdInvoiceDetail_Remark1 = "Remark1";
        const string pconst_grdInvoiceDetail_Createdby = "Createdby";
        const string pconst_grdInvoiceDetail_CreationDate = "CreationDate";
        const string pconst_grdInvoiceDetail_ModifyBy = "ModifyBy";
        const string pconst_grdInvoiceDetail_ModificationDate = "ModificationDate";

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";

        const int pconst_grdInvoiceDetail_ColIndex_Select = 0;
        const int pconst_grdInvoiceDetail_ColIndex_InvoicePaymentDetailID = 1;
        const int pconst_grdInvoiceDetail_ColIndex_ReferenceID = 2;
        const int pconst_grdInvoiceDetail_ColIndex_InvoicePaymentID = 3;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocID = 5;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocDetailID = 6;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocNo = 8;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocDate = 9;
        const int pconst_grdInvoiceDetail_ColIndex_DueDocDate = 10;
        const int pconst_grdInvoiceDetail_ColIndex_PartyInvoiceNo = 11;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocAmount = 12;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocBalanceAmount = 13;
        const int pconst_grdInvoiceDetail_ColIndex_Amount = 14;
        const int pconst_grdInvoiceDetail_ColIndex_RefDocSoftwareSubComponent = 15;
        const int pconst_grdInvoiceDetail_ColIndex_AdjustedAmount = 16;
        const int pconst_grdInvoiceDetail_ColIndex_TotalBillDiscountAmount = 17;
        const int pconst_grdInvoiceDetail_ColIndex_EmployeeEarningAccountDefinationID = 18;
        const int pconst_grdInvoiceDetail_ColIndex_SalesOrganizationID = 19;
        const int pconst_grdInvoiceDetail_ColIndex_DistributionChannelID = 20;
        const int pconst_grdInvoiceDetail_ColIndex_ContractTypeAccountDefinationID = 21;
        const int pconst_grdInvoiceDetail_ColIndex_EmployeeID = 22;
        const int pconst_grdInvoiceDetail_ColIndex_Remark = 23;
        const int pconst_grdInvoiceDetail_ColIndex_Remark1 = 24;
        const int pconst_grdInvoiceDetail_ColIndex_Createdby = 25;
        const int pconst_grdInvoiceDetail_ColIndex_CreationDate = 26;
        const int pconst_grdInvoiceDetail_ColIndex_ModifyBy = 27;
        const int pconst_grdInvoiceDetail_ColIndex_ModificationDate = 28;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationunit.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDetailOrganizationunit.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvInvoiceno.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvInvoicedate.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();

                rqfvReferenceEntryDate.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvPartyNature.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvDetailPartyNature.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvOneTimeRegular.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvDetailOneTimeRegular.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvPartyCode.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvPartyName.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvPaymentMode.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvDetailPartyCode.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvDetailPartyName.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvDetailPaymentMode.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvAmount.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvDetailCurrency.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvCaseDetail.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvBankDetail.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                rqfvDetailPaymentRoute.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                //rqfvDetailPaymentCategory.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                rqfvDetailPaymentType.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
                rqfvPaymentType.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
                rqfvSalesManCode.ErrorMessage = (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet) == null ? null : (ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet).Tables[pconstDataSet_Table_TInvoicePayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet) == null ? null : (ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet).Tables[pconstDataSet_Table_TInvoicePayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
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
                ViewState["RecordToBeDeleted"] = false;

                //*** Screen wise changes
                ViewState["InvoicePaymentID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InvoicePaymentID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet).Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtInvoiceNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                //>>
                //Set_Calendar_Property(dtpInvoiceDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpReferenceEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbPartyNature.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyTypeSoftwaresubcomponentID"].ToString();
                cmbOneTimeRegular.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();
                hdfPartyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyID"].ToString();
                txtPartyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyCode"].ToString();
                txtPartyDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Party"].ToString();
                txtPartyName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyName"].ToString();
                cmbPaymentRoute.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                cmbPaymentMode.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                cmbPaymentMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                hdfBankID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                txtBankCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                txtBank.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();

                hdfCashID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                txtCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                txtCashDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                txtBankCharges.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankCharges"].ToString());
                txtInstrumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();

                hdfSalesManID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesManCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesMan.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();
                txtPartyInvoiceNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyInvoiceNumber"].ToString();


                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpInstrumentDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);

                    //Set_Calendar_Property(dtpInstrumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDate"].ToString() == "")
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }

                if (txtBankDate.SelectedDate != null)
                {
                    dtpInvoiceDate.Enabled = false;
                }
                else
                {
                    dtpInvoiceDate.Enabled = true;
                }
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["AdjustedAmount"].ToString());
                txtTotalDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TotalDiscountAmount"].ToString());
                ViewState["Currency"] = cmbCurrency.SelectedValue;

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                //Set_Reversal_Information();

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;
                cmbCurrency.Enabled = false;
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                ActivateRelatedButtons();
                cmbInvoiceCategory.SelectedValue = "";
                cmbInvoiceSubCategory.SelectedValue = "";
                SetPartyNatureControls(false, false);
                cmbInvoiceCategory.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PaymentTypeSoftwaresubcomponentID"].ToString();
                SetInvoiceCategoryControls(false);
                SetOneTimeRegularControls(false);
                SetPaymentModeControls(false);

                if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
                {
                    txtPartyCode.ReadOnly = true;
                    imgbtnPartyCode.Enabled = false;
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    txtPartyCode.Text = "";
                    txtPartyDescription.Text = "";
                    hdfPartyID.Value = "";
                }
                if (Convert.ToInt32(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt))
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    txtPartyCode.ReadOnly = true;
                    imgbtnPartyCode.Enabled = false;
                }

                txtTotalAmount.Text = txtAmount.Text;
                //SetPaymentCategory(false);
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();



                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();

                lblAuthorizationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                // {
                btnGetDetail.Enabled = false;
                //}
                //else
                //{
                //    btnGetDetail.Enabled = true;
                //}

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, false);
                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows.Count.ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows.Count.ToString());
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] = null;
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                if ((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    decimal varTotalAmount = 0;
                    for (int i = 0; i < (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]);

                    }
                    txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                }
                //  

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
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
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtInvoiceNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyInvoiceNumber"] = txtPartyInvoiceNumber.Text.Trim();
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                //if (txtBankDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.Text));
                //}

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyTypeSoftwaresubcomponentID"] = cmbPartyNature.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPartyNature.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"] = cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyID"] = hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyCode"] = txtPartyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Party"] = txtPartyDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PartyName"] = txtPartyName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPaymentMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDetailID"] = hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBank.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["BankCharges"] = txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CashDetailID"] = hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtCashCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtCashDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesManCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesMan.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["Amount"] = txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["AdjustedAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["TotalDiscountAmount"] = txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalDiscountAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["PaymentTypeSoftwaresubcomponentID"] = cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PM_ACC_TInvoicePayment_DataSet"] = Sql_MyDataSet;
                //Set_Reversal_Information();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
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

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }

            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpInvoiceDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpReferenceEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbPartyNature.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString();
            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            SetPartyNatureControls(false, true);
            //SetPaymentCategory(false);
            cmbOneTimeRegular.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            SetOneTimeRegularControls(false);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            paymentMode();
            SetPaymentModeControls(false);
            Set_Default_OU_Value();
        }

        #endregion

        #region Set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationunit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInvoiceNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
            }
            else if (sender == dtpInvoiceDate)
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbPartyNature.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (cmbOneTimeRegular.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOneTimeRegular.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (txtSalesManCode.Text == "" && lblSalesMan.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
                else if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpReferenceEntryDate)
            {
                if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbPartyNature.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (cmbOneTimeRegular.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOneTimeRegular.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (txtSalesManCode.Text == "" && lblSalesMan.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
                else if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbPartyNature)
            {
                if (cmbPartyNature.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (cmbOneTimeRegular.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOneTimeRegular.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (txtSalesManCode.Text == "" && lblSalesMan.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
                else if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbOneTimeRegular)
            {
                if (cmbOneTimeRegular.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOneTimeRegular.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
                else if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (txtSalesManCode.Text == "" && lblSalesMan.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
                else if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbInvoiceCategory)
            {
                if (cmbInvoiceCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                }
                else if (txtSalesManCode.Text == "" && lblSalesMan.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
                else if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtSalesManCode)
            {
                if (txtSalesManCode.Text == "" && lblSalesMan.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
                else if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtPartyCode)
            {
                if (txtPartyCode.Text == "" && lblPartyCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtPartyName)
            {
                if (txtPartyName.Text == "" && lblPartyName.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbPaymentRoute)
            {
                if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbPaymentMode)
            {
                if (cmbPaymentMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && lblExchangeRate.Font.Bold == true && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtCashCode)
            {
                if (txtCashCode.Text == "" && lblCashCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtBankCode)
            {
                if (txtBankCode.Text == "" && lblBank.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (txtInstrumentNumber.Text == "" && lblInstrumentNumber.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && lblInstrumentDate.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpInstrumentDate)
            {
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else if (cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpInvoiceDateFrom)
            {
                if (dtpInvoiceDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDateFrom);
                }
                else if (dtpInvoiceDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpInvoiceDateTo)
            {
                if (dtpInvoiceDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpInvoiceDueDateFrom)
            {
                if (dtpInvoiceDueDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDueDateFrom);
                }
                else if (dtpInvoiceDueDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDueDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDateFrom);
                }
            }
            else if (sender == dtpInvoiceDueDateTo)
            {
                if (dtpInvoiceDueDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDueDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDateFrom);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtInvoiceNoFrom.Attributes.Remove("onkeydown");
                txtInvoiceNoTo.Attributes.Remove("onkeydown");
                imgbtnInvoiceNoFrom.Enabled = false;
                imgbtnInvoiceNoTo.Enabled = false;
                txtNumberingTypeDescription.Text = "";
                txtInvoiceNo.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                dtpReferenceEntryDate.SelectedDate = null;
                dtpInvoiceDate.SelectedDate = null;
                txtOrganizationUnitCode2.Text = "";
                txtOrganizationUnitDescription2.Text = "";
                hdfOrganizationUnitID2.Value = "";
                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
                txtCashCode.Text = "";
                dtpInvoiceDate.Enabled = true;
                txtCashDescription.Text = "";
                hdfCashID.Value = "";
                txtInvoiceNoFrom.Text = "";
                hdfInvoiceNoFromReferenceID.Value = "";
                txtInvoiceNoTo.Text = "";
                hdfInvoiceNoToID.Value = "";
                txtInvoiceAmountFrom.Text = "";
                txtInvoiceAmountTo.Text = "";
                dtpInvoiceDateFrom.SelectedDate = null;
                dtpInvoiceDateTo.SelectedDate = null;
                txtBankDate.SelectedDate = null;
                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                txtBankCharges.Text = "";
                txtNetPayment.Text = "";
                hdfSalesManID.Value = "";
                txtSalesManCode.Text = "";
                txtSalesMan.Text = "";
                txtPartyinvno.Text = "";
                ViewState["InvoicePaymentID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["RecordToBeDeleted"] = false;
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                txtPartyCode.Attributes.Remove("onkeydown");
                lblInvoiceNo.Font.Bold = true;
                rqfvInvoiceno.Enabled = true;
                //*** Screen wise changes
                btnGetDetail.Enabled = true;
                //cmbPartyNature.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbOneTimeRegular.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfPartyID.Value = "";
                txtPartyCode.Text = "";
                txtPartyDescription.Text = "";
                txtPartyName.Text = "";
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalDiscountAmount.Text = "";
                cmbInvoiceSubCategory.Items.Clear();
                cmbInvoiceCategory.Items.Clear();
                cmbCurrency.Enabled = true;
                txtPartyInvoiceNumber.Text = "";

                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                lblStatusSet.Text = "";
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                cmbNumberingSystem.Enabled = true;
                SetPaymentModeControls(false);
                SetOneTimeRegularControls(false);

                txtTotalAmount.Text = "";

                //Set_Calendar_Property(dtpInvoiceDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReferenceEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpInvoiceDueDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpInvoiceDueDateTo, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpInstrumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpInvoiceDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpInvoiceDateTo, objLogin_Information.ServerDate);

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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] = null;
                ActivateRelatedButtons();
                //Set_Reversal_Information();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PM_ACC_TInvoicePayment_DataAdapter"] = null;
                ViewState["PM_ACC_TInvoicePayment_DataSet"] = null;

                if ((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet) != null)
                    (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                grdInvoiceDetail.DataSource = (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet);
                grdInvoiceDetail.DataBind();
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
                int varInvoicePaymentID,
                int varReferenceID,
                byte varSituationID,
                int varRefDocSoftwareSubComponentID,
                bool varFromPageLoad
           )
        {
            try
            {
                if (Search_Detail_Information(varInvoicePaymentID, varReferenceID, varSituationID, varRefDocSoftwareSubComponentID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceDetail.VirtualItemCount = (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count;
                    grdInvoiceDetail.CurrentPageIndex = 0;
                    grdInvoiceDetail.DataSource = (DataSet)ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"];
                    grdInvoiceDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varInvoicePaymentID,
                int varReferenceID,
                byte varSituationID,
                int varRefDocSoftwareSubComponentID,
                bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varInvoicePaymentID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceDetail);
                    ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varInvoicePaymentID == 0 && varFromPageLoad == false && varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].AcceptChanges();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    returnVal = objWS_Account.PM_ACC_TInvoicePayment_Search_Detail_Information(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, varReferenceID, varInvoicePaymentID, varSituationID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt16(cmbPartyNature.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPartyNature.SelectedValue),
                    Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue),
                    Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                    txtPartyName.Text.Trim(),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    varRefDocSoftwareSubComponentID,
                    txtInvoiceNoFrom.Text.Trim(),
                    txtInvoiceNoTo.Text.Trim(),
                    Convert.ToDateTime(dtpInvoiceDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDateFrom.SelectedDate.ToString()))),
                    Convert.ToDateTime(dtpInvoiceDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDateTo.SelectedDate.ToString()))),
                    Convert.ToDateTime(dtpInvoiceDueDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDueDateFrom.SelectedDate.ToString()))),
                    Convert.ToDateTime(dtpInvoiceDueDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDueDateTo.SelectedDate.ToString()))),
                    Convert.ToDecimal(txtInvoiceAmountFrom.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceAmountFrom.Text.Trim())),
                    Convert.ToDecimal(txtInvoiceAmountTo.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInvoiceAmountTo.Text.Trim())),
                    Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value), txtPartyinvno.Text,
                    out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if ((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count != 0 && varSituationID == 1)
                        {
                            CheckForRepeatedProductContstituent(SQL_MyDataSet_Detail_Information);
                            (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        }
                        else
                        {
                            ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                        }
                    }


                    //ViewState["PM_ACC_TInvoicePayment_Detail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;

                    //if(SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count ==0)
                    //{
                    //    ajxmngr.Alert("No Record Found.");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    //}

                    //if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                    //}
                    //else
                    //{
                    //    ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    //}
                    //}
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
                objLogin_Information = null;
            }
            return returnVal;
        }

        #endregion

        private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataRow dr_Old;
            DataRow[] dr_New = null;
            short varRefDocSoftwareSubComponentID;
            int varRefDocId, varRefDocRefID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRefDocSoftwareSubComponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID]);
                    varRefDocId = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocID]);
                    varRefDocRefID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocReferenceID]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                }
                ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
            }


        }

        #region CheckForRepeatedProductContstituent

        private void CheckForRepeatedProductContstituent(DataSet SQL_MyDataSet_New_Detail_Information)
        {
            DataSet SQL_MyDataSet_Old_Detail_Information = new DataSet();
            SQL_MyDataSet_Old_Detail_Information = (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = 0; j < SQL_MyDataSet_New_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows[i][(pconst_grdInvoiceDetail_ColIndex_RefDocID)].ToString() == SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdInvoiceDetail_ColIndex_RefDocID].ToString()
                                && SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows[i][(pconst_grdInvoiceDetail_ColIndex_RefDocReferenceID)].ToString() == SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdInvoiceDetail_ColIndex_RefDocReferenceID].ToString())
                            {
                                SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdInvoiceDetail_ColIndex_Select] = true;
                            }
                        }
                    }
                    for (int i = 0; i < SQL_MyDataSet_New_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_ColIndex_Select]) == true)
                        {
                            SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[i].Delete();
                        }
                    }
                    SQL_MyDataSet_New_Detail_Information.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Old_Detail_Information = null;
            }

        }

        #endregion
        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"];
            decimal varTotalAmount = 0;
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ Check Privileges

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //Date Validations
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //.. Allow Future Tran. Date Start
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReferenceEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)//Allow
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //end
                //$$ Reversal date Validation
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //if (dtpReversalDate.SelectedDate == null)
                //{
                //    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (dtpInvoiceDate.SelectedDate > dtpReversalDate.SelectedDate)
                //{
                //    ajxmngr.Alert("Reversal Date Must Not Be Less Than Invoice Date.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                //{
                //    ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                objWS_Account = new WS_DentaSoft.WS_Account();
                int varReturnValue = 0;
                decimal varPaymentLimit = 0;
                //varReturnValue = objWS_Account.PM_ACC_TInvoicePayment_SavingValidations_Reverse(Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out varPaymentLimit);

                //switch (varReturnValue)
                //{

                //    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed:
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed]["Description"].ToString() + varPaymentLimit);
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //}

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    varReturnValue = 0;
                //    varReturnValue = objWS_Account.PM_ACC_TInvoicePayment_SavingValidations_Detail(objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["InvoicePaymentID"]),
                //    Convert.ToInt32(ViewState["ModuleReferenceID"]),
                //    Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocReferenceID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocDetailID]),
                //    Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocAmount]),
                //    Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]),
                //    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_EmployeeEarningAccountDefinationID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_SalesOrganizationID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_DistributionChannelID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_EmployeeID]),
                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_ContractTypeAccountDefinationID]),
                //    Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                //        //Convert.ToByte(cmbStatus.SelectedValue),
                //    1);
                //    if (varReturnValue != 0)
                //    {
                //        switch (varReturnValue)
                //        {
                //            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                //                {
                //                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                //                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //        }
                //    }
                //}
                //}

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                Page page = HttpContext.Current.CurrentHandler as Page;

                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time
                  && Convert.ToByte(cmbPaymentRoute.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                //}
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time
                  && Convert.ToByte(cmbPaymentRoute.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
                }
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) != (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time
                  && Convert.ToByte(cmbPaymentRoute.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Four;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet);

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] = SQL_MyDataSet_MultiLanguage_Information;

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"];

                //    if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReversalDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    //if (Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))) < Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"] == DBNull.Value ? objLogin_Information.ServerDate.Date : Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]))
                //    //{
                //    //    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    //}
                //}
                //if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && dtpInstrumentDate.SelectedDate.ToString() != null)
                //{
                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblInstrumentDate, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpInstrumentDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //if ((bool)ViewState["ScreenInEditMode"] == true)
                //{
                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet);
                //    if (Convert.ToInt16(cmbPartyNature.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPartyNature.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["PartyTypeSoftwaresubcomponentID"]))
                //    {
                //        ViewState["RecordToBeDeleted"] = true;
                //    }
                //    else
                //    {
                //        ViewState["RecordToBeDeleted"] = false;
                //    }
                //}

                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdInvoiceDetail_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToDecimal(txtAmount.Text == "" ? "0" : txtAmount.Text) == 0)
                {
                    ajxmngr.Alert("Please Provide Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //**********//**********//**********
                //if ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))) && ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled)))))
                //{
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Select]) == true)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]) == 0)
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Amount, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount]) && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount]) < 0)
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Amount, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]);
                        // varTotalAdjustedAmount = varTotalAdjustedAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_AdjustedAmount]);
                        // varTotalDiscountAmount = varTotalDiscountAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_TotalBillDiscountAmount]);

                    }
                }
                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType && txtAmount.Text != "")
                {
                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) != varTotalAmount)
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, 0, pconst_grdInvoiceDetail_Select, false);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                //}
                //**********//**********//**********//**********//**********//**********//**********//**********//**********

                //if (txtAdjustmentAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType && txtAdjustmentAmount.Text != "")
                //{
                //    if (Convert.ToDecimal(txtAdjustmentAmount.Text) != varTotalAdjustedAmount)
                //    {
                //        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                //        BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdInvoiceDetail, 0, pconst_grdInvoiceDetail_Select, false);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //if (txtTotalDiscountAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType && txtTotalDiscountAmount.Text != "")
                //{
                //    if (Convert.ToDecimal(txtTotalDiscountAmount.Text) != varTotalDiscountAmount)
                //    {
                //        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                //        BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdInvoiceDetail, 0, pconst_grdInvoiceDetail_Select, false);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                //$$ DebitCredit Validation
                // if session null then it will search the data and then validate
                if (Convert.ToInt16(cmbPartyNature.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) && Convert.ToInt16(cmbPartyNature.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) && Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))
                {
                    if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] == null)
                    {
                        WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                        SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, false);

                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdInvoiceDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] != null)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet).Tables[0.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdInvoiceDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                //$$ Date Validations & Amount Validations***
                // if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                //{


                objWS_Account = new WS_DentaSoft.WS_Account();
                int varReturnValue1 = 0;
                decimal varPaymentLimit1 = 0;
                varReturnValue1 = objWS_Account.PM_ACC_TInvoicePayment_SavingValidations(Convert.ToInt16(cmbPartyNature.SelectedValue), Convert.ToByte(cmbPaymentRoute.SelectedValue), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue),
                    Convert.ToByte(cmbOneTimeRegular.SelectedValue),
                    Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text.Trim())), (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out varPaymentLimit1,
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                switch (varReturnValue1)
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
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode.Text == "" ? txtPartyName : txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode.Text == "" ? txtPartyName : txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed]["Description"].ToString() + varPaymentLimit);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode.Text == "" ? txtPartyName : txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode.Text == "" ? txtPartyName : txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven:
                        {
                            ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode.Text == "" ? txtPartyName : txtPartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }

                //// For Suppiler 30/08/2017
                if ((Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) && (BL_Common.Form_Common_Method.Check_Accountdefination_GL
                    (Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                    Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                    0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))))
                {
                    ajxmngr.Alert("General Ledger Account is not available for : " + txtPartyCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // new checking related to customer;
                if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
                {
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Customer(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                    }
                }
                else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                {
                    // new checking related to supplier------;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                    }
                }

                // checking related to employee..........
                if (Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value) != 0)
                {
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                            {
                                if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                else
                                {
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                                }
                            }
                    }
                }
                //if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                //{
                //    varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                //        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                //        Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //    varBankCreditLimit = objWS_Account.FI_ACC_MBankDetails_CreditLimit(Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value));
                //    decimal varBankBalance = varTotalBankCashClosingAmount + varBankCreditLimit;
                //    if (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                //    {
                //        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString() + " Total Amount is " + Math.Round(varBankBalance,2));
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //else
                //{
                //    varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                //        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                //        Convert.ToByte(cmbCurrency.SelectedValue), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));


                //    if (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                //    {
                //        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString() + " Total Amount is " + Math.Round(varTotalBankCashClosingAmount, 2));
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                // << detail validation ...............
                objWS_Account = new WS_DentaSoft.WS_Account();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Select]) == true)
                    {

                        varReturnValue = 0;
                        varReturnValue = objWS_Account.PM_ACC_TInvoicePayment_SavingValidations_Detail(objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["InvoicePaymentID"]),
                        Convert.ToInt32(ViewState["ModuleReferenceID"]),
                        Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocReferenceID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocDetailID]),
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocAmount]),
                        Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]),
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_EmployeeEarningAccountDefinationID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_SalesOrganizationID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_DistributionChannelID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_EmployeeID]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_ContractTypeAccountDefinationID]),
                        Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                        Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
);
                        if (varReturnValue != 0)
                        {
                            switch (varReturnValue)
                            {

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CommissionGroup_NotPresent_In_System_Configuration]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Debit_CommissionGroup_Account]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Credit_CommissionGroup_Account]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Amount, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive:
                                    {
                                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_SalesPesron_ForInvoice]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdInvoiceDetail, i, pconst_grdInvoiceDetail_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //>>
                            }
                        }
                    }
                }
                // }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
                rqfvInvoiceno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceNo.Font.Bold = false;
                lblInvoiceNo.Font.Italic = false;
                rqfvInvoiceno.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode2, txtOrganizationUnitCode2.ID, imgbtnOrganizationUnit2.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode2, txtOrganizationUnitCode2.ID, imgbtnOrganizationUnit2.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode, txtCashCode.ID, imgbtnCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBankCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesManCode, txtSalesManCode.ID, imgbtnSalesManCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_reversal);

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesManCode, txtSalesManCode.ID, imgbtnSalesManCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesMan, txtSalesMan.ID, imgbtnSalesManCode.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment);
        }
        #endregion

        protected void Set_Attribute_ForInvoiceSubCategory(bool varFromPageLoad)
        {
            if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.RealEstate, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.RealEstate, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.RealEstate, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.RealEstate, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.RealEstate, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.RealEstate, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_CreditNotePayment))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote_WOI))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            // <<for EMPLOYEE
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                rqfvPartyCode.Enabled = false;
                rqfvDetailPartyCode.Enabled = false;
                lblPartyCode.Font.Bold = false;
                txtPartyCode.ReadOnly = true;
                imgbtnPartyCode.Enabled = false;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");

                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers), txtInvoiceNoFrom, txtInvoiceNoFrom.ID, imgbtnInvoiceNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers), txtInvoiceNoTo, txtInvoiceNoTo.ID, imgbtnInvoiceNoTo.ID, "", 0, "");

                imgbtnInvoiceNoFrom.Enabled = true;
                imgbtnInvoiceNoTo.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
            //>>>>>
            else
            {
                txtInvoiceNoFrom.Attributes.Remove("onkeydown");
                txtInvoiceNoTo.Attributes.Remove("onkeydown");
                imgbtnInvoiceNoFrom.Enabled = false;
                imgbtnInvoiceNoTo.Enabled = false;
                if (varFromPageLoad == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                }
                lnkbtnCostCenterDetail.Enabled = false;
            }
            txtInvoiceNoFrom.Text = "";
            txtInvoiceNoTo.Text = "";
            hdfInvoiceNoFromReferenceID.Value = "";
            hdfInvoiceNoToID.Value = "";
        }

        #region Update_Record
        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                //$$$ If Screen is in edit mode then update record

                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.PM_ACC_TInvoicePayment_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["InvoicePaymentID"]),
                                                                                Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                                                                txtInvoiceNo.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(),
                                                                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                                                                                Convert.ToInt16(cmbPartyNature.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPartyNature.SelectedValue),
                                                                                Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue),
                                                                                Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                                                                                txtPartyInvoiceNumber.Text.Trim(),
                                                                                Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                                                                                txtPartyName.Text.Trim(),
                                                                                Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                                                                                Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                                                                                Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                                                                                Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                                                                                Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                                                                                txtInstrumentNumber.Text.Trim(),
                                                                                Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                                                                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                                                                Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                                                                                Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                                                                                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim())),
                                                                                Convert.ToDecimal(txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalDiscountAmount.Text.Trim())),
                                                                                Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text.Trim())),
                                                                                txtRemark.Text, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, Convert.ToBoolean(ViewState["RecordToBeDeleted"]), (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet),
                                                                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet).Copy()),
                                                                                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet).Copy()));

                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);

                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varTransactionNumber)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            varTransactionNumber = "";
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters

                varError_Number = objWS_Account.PM_ACC_TInvoicePayment_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    1,
                    txtInvoiceNo.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString())), txtReferenceEntryNumber.Text.Trim(),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString())),
                    txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                    Convert.ToInt16(cmbPartyNature.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPartyNature.SelectedValue),
                    Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue),
                    Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                    txtPartyInvoiceNumber.Text.Trim(),
                    Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                    txtPartyName.Text.Trim(),
                    Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                    Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim())),
                    Convert.ToDecimal(txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalDiscountAmount.Text.Trim())),
                    Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text.Trim())),
                    txtRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    varFromAuthorized, (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet)), ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet).Copy()), out varTransactionNumber);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        // ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["InvoicePaymentNo"] = varTransactionNumber;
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
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        //#region Cancel_Record

        //protected void Cancel_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"]).Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //}

        //#endregion

        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_reversal, 0, Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"]).Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"]).Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
        //        ((DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"]).Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate.ToString();
        //        ((DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"]).Tables[pconstDataSet_Table_TInvoicePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), objLogin_Information.LoginLanguageID, true);
            //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOneTimeRegular, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPartyNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Payment_PartyType, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

        }

        //protected void Set_Reversal_Information()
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

        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        rqfvReversalDate.Enabled = true;
        //    }
        //    else
        //    {
        //        rqfvReversalDate.Enabled = false;
        //        dtpReversalDate.SelectedDate = null;
        //        txtReversalRemark.Text = "";
        //    }
        //}

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.InvoicePayment_PaymentMode) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.InvoicePayment_PaymentMode) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    }
        //}

        //protected void Set_MultiLanguage_Attribute(byte varFunctionID)
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + varFunctionID + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + varFunctionID + "')");
        //}


        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            Page page = HttpContext.Current.CurrentHandler as Page;

            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time
                  && Convert.ToByte(cmbPaymentRoute.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}
            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time
              && Convert.ToByte(cmbPaymentRoute.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
            }
            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) != (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time
              && Convert.ToByte(cmbPaymentRoute.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Four;
            }


            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + ",'" + ViewState["InvoicePaymentID"].ToString() + "','" + ViewState["ModuleReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #region Activate_Related_Buttons

        private void SetRelatedButtonsAttributes()
        {
            lnkbtnSupplierAdvance.Attributes.Add("OnClick", "Open_Supplier_Advance()");
            lnkbtnSupplierDebitCreditNote.Attributes.Add("OnClick", "Open_Supplier_DebitCredit_Note()");
            lnkbtnSupplierAdjustmentVoucher.Attributes.Add("OnClick", "Open_Supplier_AdjustmentVoucher()");
            ActivateDeactivateRelatedButtons();
        }

        private void ActivateDeactivateRelatedButtons()
        {
            string varUrl_Advance = "";
            short varSoftwareSubComponentID_Advance = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Advance, ref varUrl_Advance);

            if (varUrl_Advance != "")
            {
                lnkbtnSupplierAdvance.Enabled = true;
            }
            else
            {
                lnkbtnSupplierAdvance.Enabled = false;
                lnkbtnSupplierAdvance.Attributes.Remove("OnClick");
            }

            string varUrl_Note = "";
            short varSoftwareSubComponentID_Note = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Note, ref varUrl_Note);

            if (varUrl_Note != "")
            {
                lnkbtnSupplierDebitCreditNote.Enabled = true;
            }
            else
            {
                lnkbtnSupplierDebitCreditNote.Enabled = false;
                lnkbtnSupplierDebitCreditNote.Attributes.Remove("OnClick");
            }

            string varUrl_Voucher = "";
            short varSoftwareSubComponentID_Voucher = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Voucher, ref varUrl_Voucher);

            if (varUrl_Voucher != "")
            {
                lnkbtnSupplierAdjustmentVoucher.Enabled = true;
            }
            else
            {
                lnkbtnSupplierAdjustmentVoucher.Enabled = false;
                lnkbtnSupplierAdjustmentVoucher.Attributes.Remove("OnClick");
            }
        }

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["InvoicePaymentID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment + "," + 0 + ")");


                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtInvoiceNo.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "INVOICE PAYMENT";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.InvoicePayment;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["InvoicePaymentID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmInvoicePayment);

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["InvoicePaymentID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["RecordToBeDeleted"] = false;
                    // 
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    //Set_Reversal_Information();
                    ActivateRelatedButtons();
                    SetRelatedButtonsAttributes();
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmInvoicePayment, 12084, 2, "Ar", "Metacube", "Common_i18N");
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdInvoiceDetail.Columns[pconst_grdInvoiceDetail_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdInvoiceDetail.Columns[pconst_grdInvoiceDetail_ColIndex_Remark1].Visible = false;
                    }
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), 0, true);

                    //Grid New Code
                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    }

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtInvoiceNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objLogin_Information = null;
                    objWS_Account = null;
                }
            }
        }

        #region Operation Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TInvoice_payment.rpt"));
            if (objWS_Report.Invoice_Payment(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt32(ViewState["InvoicePaymentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            string varTransactionNumber = "";
            if (Page.IsValid)
            {
                int varError_Number = 0;

                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        //{
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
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
                            varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.Save, out varTransactionNumber);
                        }
                        //}
                        // break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        // {
                        //Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                        }
                        //}
                        //break;

                        //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                        //{
                        // Reverse_Record(sender);
                        // }
                        // break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        // {
                        // Cancel_Record();
                        // }
                        //break;
                        //}
                    }
                }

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
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.PM_ACC_TInvoicePayment_Search(0, 0, 0, 0, txtInvoiceNo.Text == "" ? "" : txtInvoiceNo.Text.Trim(), objLogin_Information.NullDate,
                        "", objLogin_Information.NullDate, txtReversalNumber.Text == "" ? "" : txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, "", 0, "", 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.PM_ACC_TInvoicePayment_Search(0, 0,
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                    txtInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text.Trim(),
                    Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReferenceEntryDate.SelectedDate.ToString()))),
                    txtReversalNumber.Text.Trim(),
                    Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                    Convert.ToInt16(cmbPartyNature.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPartyNature.SelectedValue),
                    Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue),
                    Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue),
                    txtPartyInvoiceNumber.Text.Trim(),
                    Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                    txtPartyName.Text.Trim(),
                    Convert.ToInt32(hdfSalesManID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesManID.Value),
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PM_ACC_TInvoicePayment_DataSet"] = Sql_MyDataSet;
                    Session["PM_ACC_TInvoicePayment_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_ACC_TInvoicePayment_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PM_ACC_TInvoicePayment_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
        //        {
        //            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                int varError_Number = 0;
        //                //int varInvoicePaymentID = 0;
        //                string varTransactionNumber = "";
        //                switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                {
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                        if ((bool)ViewState["ScreenInEditMode"] == true)
        //                        {
        //                            varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, out varTransactionNumber);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                            }
        //                        }
        //                        break;
        //                }
        //            }
        //        }
        //    }
        //}

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_Payment))
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceSubCategory.SelectedValue), false);
                        ViewState["Set_Edit_Delete_Column"] = true;
                        if ((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            ajxmngr.Alert("No Record(s) Found.");
                        }
                        return;
                    }

                    if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceSubCategory.SelectedValue) == 0)
                    {
                        ajxmngr.Alert("Please Select Payment category ");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                        return;
                    }
                    if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract) && Convert.ToByte(cmbCurrency.SelectedValue) != Convert.ToByte(objLogin_Information.LocalCurrencyID))
                    {
                        ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                        return;
                    }

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceSubCategory.SelectedValue), false);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    if ((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                    }


                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
        }

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePayment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet((ViewState["PM_ACC_TInvoicePayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search Component

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNo_textChanged(sender, e);
        }

        protected void txtInvoiceNo_textChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, txtInvoiceNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, txtInvoiceNo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                txtReversalNumber.Text = "";
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtInvoiceNo.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                ViewState["ImageButtonClicked"] = false;

            }
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationunitID.Value != "" && grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            hdfPartyID.Value = "";
            txtPartyCode.Text = "";
            txtPartyDescription.Text = "";
            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgbtnOrganizationUnit2_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode2_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode2_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode2.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode2.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode2.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode2.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode2.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode2.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrganizationUnitID2.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode2.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitDescription2.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode2);
            }
        }

        protected void imgbtnBankCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCode_TextChanged(sender, e);
        }
        protected void imgbtnCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCashCode_TextChanged(sender, e);
        }

        protected void imgbtnPartyName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPartyName_TextChanged(sender, e);
        }

        protected void imgbtnSalesManCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesManCode_TextChanged(sender, e);
        }

        protected void txtSalesManCode_TextChanged(object sender, EventArgs e)
        {

            if (hdfOrganizationunitID.Value == "")
            {
                txtSalesManCode.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesManCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesManCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationunitID.Value), objLogin_Information.LoginWarehouseID, 0, txtSalesManCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
            //For test Commeted **    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesManCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesManCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtSalesManCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesManCode.ID, out My_DataRow,
                //3, 0, 0
                (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                );
            ViewState["ImageButtonClicked"] = false;
            hdfSalesManID.Value = My_DataRow["ID"].ToString();
            txtSalesManCode.Text = My_DataRow["Code"].ToString();
            txtSalesMan.Text = My_DataRow["Description"].ToString();
            ViewState["SalesMan"] = txtSalesManCode.Text.Trim();
            if (hdfSalesManID.Value != "")
            {
                Set_Focus_To_Next_Control(txtSalesManCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
            }

        }


        protected void txtCashCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                txtCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCashCode.ID, out My_DataRow,
            0, txtCashCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);

            hdfCashID.Value = My_DataRow["ID"].ToString();
            txtCashCode.Text = My_DataRow["Code"].ToString();
            txtCashDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                Set_Focus_To_Next_Control(txtCashCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
            }
        }

        protected void imgbtnInvoiceNoFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNoFrom_TextChanged(sender, e);
        }
        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten));
            txtInvoiceNo.Text = "";
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
            ViewState["ImageButtonClicked"] = false;

        }


        protected void txtBankCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                txtBankCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, false, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
            hdfBankID.Value = My_DataRow["ID"].ToString();
            txtBankCode.Text = My_DataRow["Code"].ToString();
            txtBank.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    Set_Focus_To_Next_Control(txtBankCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);

                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
            }
        }

        protected void txtInvoiceNoFrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbInvoiceSubCategory.SelectedValue == "" || cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                txtInvoiceNoFrom.Text = "";
                return;
            }
            if (cmbPartyNature.SelectedValue == "" || cmbPartyNature.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                txtInvoiceNoFrom.Text = "";
                return;
            }
            if (cmbOneTimeRegular.SelectedValue == "" || cmbOneTimeRegular.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                txtInvoiceNoFrom.Text = "";
                return;
            }
            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) || Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfPartyID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                    txtInvoiceNoFrom.Text = "";
                    return;
                }
                else if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtPartyName.Text == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
                    txtInvoiceNoFrom.Text = "";
                    return;
                }
            }
            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) && Convert.ToInt16(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfPartyID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                    txtInvoiceNoFrom.Text = "";
                    return;
                }
            }

            if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))// || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, Convert.ToInt16(cmbInvoiceSubCategory.SelectedValue), txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoFromID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others) && Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            // FOR EMPLOYEE
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Payment), txtInvoiceNoFrom.Text.Trim(), Convert.ToInt16(cmbInvoiceSubCategory.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_CreditNotePayment))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), BL_Common.Common.Enum_SituationID.Eleven);
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            // customer Credit Note WIV
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtInvoiceNoFrom.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtInvoiceNoFrom.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Eleven);
                hdfInvoiceNoFromID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            // Supplier Credit Note WIV
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote_WOI))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, txtInvoiceNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, txtInvoiceNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.Eleven);
                hdfInvoiceNoFromID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtInvoiceNoFrom.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, 0, txtInvoiceNoFrom.Text.Trim(), Convert.ToDateTime(dtpInvoiceDateFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDateFrom.SelectedDate), "", Convert.ToDateTime(dtpInvoiceDateTo.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDateTo.SelectedDate), "", Convert.ToInt32(hdfPartyID.Value == "" ? "0" : hdfPartyID.Value));
                hdfInvoiceNoFromID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Code"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            // GOODS RECEIPT
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtInvoiceNoFrom.Text.Trim(),
                    false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoFrom.ID, out My_DataRow,

                objLogin_Information.LoginCompanyID,
                Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value),
                Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                0,
                Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
                txtInvoiceNoFrom.Text.Trim(),
                0,
                BL_Common.Common.Enum_SituationID.Three);
                hdfInvoiceNoFromID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            //>>
            if (hdfInvoiceNoFromReferenceID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
            }
        }

        protected void imgbtnInvoiceNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNoTo_TextChanged(sender, e);
        }

        protected void txtInvoiceNoTo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbInvoiceSubCategory.SelectedValue == "" || cmbInvoiceSubCategory.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                txtInvoiceNoTo.Text = "";
                return;
            }
            if (cmbPartyNature.SelectedValue == "" || cmbPartyNature.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                txtInvoiceNoTo.Text = "";
                return;
            }
            if (cmbOneTimeRegular.SelectedValue == "" || cmbOneTimeRegular.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                txtInvoiceNoTo.Text = "";
                return;
            }
            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) || Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfPartyID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                    txtInvoiceNoTo.Text = "";
                    return;
                }
                else if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtPartyName.Text == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
                    txtInvoiceNoTo.Text = "";
                    return;
                }
            }
            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) && Convert.ToInt16(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfPartyID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                    txtInvoiceNoTo.Text = "";
                    return;
                }
            }
            if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)) // || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, Convert.ToInt16(cmbInvoiceSubCategory.SelectedValue), txtInvoiceNoTo.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, txtInvoiceNoTo.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));

                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others) && Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Eleven));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation) || Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Payment), txtInvoiceNoTo.Text.Trim(), Convert.ToInt16(cmbInvoiceSubCategory.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.RealEstate, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtInvoiceNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, txtInvoiceNoTo.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_CreditNotePayment))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtInvoiceNoTo.Text.Trim(), Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue), Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value), txtPartyName.Text.Trim(), BL_Common.Common.Enum_SituationID.Eleven);

                hdfInvoiceNoToReferenceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            // Customer Credit Note
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, txtInvoiceNoTo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Eleven);
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            // Supplier Credit Note
            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote_WOI))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, txtInvoiceNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote, txtInvoiceNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.Eleven);
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtInvoiceNoTo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, 0, txtInvoiceNoTo.Text.Trim(), Convert.ToDateTime(dtpInvoiceDateFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDateFrom.SelectedDate), "", Convert.ToDateTime(dtpInvoiceDateTo.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDateTo.SelectedDate), "", Convert.ToInt32(hdfPartyID.Value == "" ? "0" : hdfPartyID.Value));
                hdfInvoiceNoToID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoToReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Code"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            else if (Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtInvoiceNoTo.Text.Trim(),
                    false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNoTo.ID, out My_DataRow,

                objLogin_Information.LoginCompanyID,
                Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value),
                Convert.ToInt32(hdfPartyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPartyID.Value),
                Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
                 0,
                txtInvoiceNoTo.Text.Trim(),
                0,
                BL_Common.Common.Enum_SituationID.Three);
                hdfInvoiceNoFromID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceNoFromReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            if (hdfInvoiceNoToID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
            }
        }

        protected void txtBankCharges_TextChanged(object sender, EventArgs e)
        {
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }
        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        #endregion

        #region  grid information

        protected void grdInvoiceDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceDetail.DataSource = (DataSet)ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"];
            }
        }

        protected void txtCalculateAmount(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
            decimal varTotalAmount = 0;


            foreach (DataRow row in (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows)
            {
                if (Convert.ToBoolean(row["Select"]) == true)
                {
                    varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdInvoiceDetail_Amount]);
                }
            }

            txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
        }

        protected void grdInvoiceDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            int varInvoicePaymentID = Convert.ToInt16((grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_InvoicePaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_InvoicePaymentDetailID].Controls[0] as RadNumericTextBox).Text));

            if (varInvoicePaymentID == 0)
            {
                if ((sender as CheckBox).Checked == true)
                {
                    int varInvoiceCategory = Convert.ToInt16((grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text);
                    if (varInvoiceCategory != (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)
                    {
                        (grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = false;
                        (grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                }
                else
                {
                    (grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (grdInvoiceDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
            }

            txtCalculateAmount(sender, e);
        }

        protected void grdInvoiceDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdInvoiceDetail.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;

                        int varInvoicePaymentID = Convert.ToInt16((dataItem[pconst_grdInvoiceDetail_InvoicePaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (dataItem[pconst_grdInvoiceDetail_InvoicePaymentDetailID].Controls[0] as RadNumericTextBox).Text);

                        if (varInvoicePaymentID == 0)
                        {
                            //(dataItem[pconst_grdInvoiceDetail_Amount].Controls[0] as RadNumericTextBox).Text = (dataItem[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text;
                            int varInvoiceCategory = Convert.ToInt16((dataItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (dataItem[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text);
                            if (varInvoiceCategory != (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)
                            {
                                (dataItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = false;
                                (dataItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdInvoiceDetail.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                        (dataItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = true;
                        (dataItem[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                }
            }

            txtCalculateAmount(sender, e);
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            ViewState["Set_Edit_Delete_Column"] = true;
            grdInvoiceDetail.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
        }

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
                {
                    if (i < grdInvoiceDetail.Items.Count)
                    {
                        grdInvoiceDetail.Items[i].Edit = true;
                    }
                }
                grdInvoiceDetail.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, null, grdInvoiceDetail, pconst_grdInvoiceDetail_RefDocDate, pconst_grdInvoiceDetail_RefDocDueDate, pconst_grdInvoiceDetail_Amount, pconst_grdInvoiceDetail_RefDocAmount, pconst_grdInvoiceDetail_RefDocBalanceAmount, pconst_grdInvoiceDetail_AdjustedAmount, pconst_grdInvoiceDetail_TotalBillDiscountAmount, pconst_grdInvoiceDetail_CreationDate, pconst_grdInvoiceDetail_ModificationDate);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

            }
        }
        protected void grdInvoiceDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varAmount = 0;
            if ((ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdInvoiceDetail_Select]) == true)
                    {
                        varAmount = varAmount + Convert.ToDouble(row[pconst_grdInvoiceDetail_Amount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdInvoiceDetail_Amount)
            {
                e.Result = varAmount;
            }
        }


        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, true, Session, item, true, pconst_grdInvoiceDetail_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceDetail_AdjustedAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdInvoiceDetail_TotalBillDiscountAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                int varInvoicePaymentID = Convert.ToInt16((item[pconst_grdInvoiceDetail_InvoicePaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceDetail_InvoicePaymentDetailID].Controls[0] as RadNumericTextBox).Text);
                if (varInvoicePaymentID == 0 && Convert.ToBoolean((item[pconst_grdInvoiceDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked) == true)
                {
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_RefDocBalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdInvoiceDetail_PartyInvoiceNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceDetail_PartyInvoiceNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdInvoiceDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdInvoiceDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                short varInvoiceCategory = 0;

                varInvoiceCategory = Convert.ToInt16((item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceDetail_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text);
                if (varInvoiceCategory == (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)
                {
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                //if ((item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdInvoiceDetail_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}
                //if ((item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdInvoiceDetail_RefDocDueDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}
                // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, item, grdInvoiceDetail, pconst_grdInvoiceDetail_RefDocDate, pconst_grdInvoiceDetail_RefDocDueDate, pconst_grdInvoiceDetail_Amount, pconst_grdInvoiceDetail_RefDocAmount, pconst_grdInvoiceDetail_RefDocBalanceAmount, pconst_grdInvoiceDetail_AdjustedAmount, pconst_grdInvoiceDetail_TotalBillDiscountAmount, pconst_grdInvoiceDetail_CreationDate, pconst_grdInvoiceDetail_ModificationDate);

            }

        }

        protected void grdInvoiceDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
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

                if (
                    (e.CommandName == RadGrid.CancelCommandName)
                    )
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"];
                    ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
        }

        protected void grdInvoiceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceDetail_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(txtDetailAmount_TextChanged);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceDetail, pconst_grdInvoiceDetail_Amount);
            }
        }

        protected void txtDetailAmount_TextChanged(object sender, EventArgs e)
        {
            txtCalculateAmount(sender, e);
        }

        #endregion

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }

        protected void cmbInvoiceSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Attribute_ForInvoiceSubCategory(false);
        }


        //private void SetPaymentCategory(bool varEditMode)
        //{           
        //    if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
        //    {
        //        foreach (RadComboBoxItem itm in cmbInvoiceSubCategory.Items)
        //        {
        //            if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment).ToString())
        //            {
        //                itm.Enabled = true;
        //            }
        //            else
        //            {
        //                itm.Enabled = false;
        //            }
        //        }
        //    }
        //    else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
        //    {
        //        foreach (RadComboBoxItem itm in cmbInvoiceSubCategory.Items)
        //        {
        //            if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment).ToString())
        //            {
        //                itm.Enabled = false;
        //            }
        //            else
        //            {
        //                itm.Enabled = true;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        foreach (RadComboBoxItem itm in cmbInvoiceSubCategory.Items)
        //        {
        //            itm.Enabled = false;
        //        }               
        //    }
        //    cmbInvoiceSubCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //}

        //protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    Set_Reversal_Information();
        //    Set_Focus_To_Next_Control(cmbStatus);
        //}


        //<<<<<<<
        protected void cmbInvoiceCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbInvoiceCategory.SelectedValue != "" && grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierAdvance"] = true;
                return;
            }
            SetInvoiceCategoryControls(true);
        }
        private void SetInvoiceCategoryControls(bool varSetFocus)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.LoginLanguageID, false);

                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }

            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning))
            {
                rqfvPartyCode.Enabled = true;
                rqfvDetailPartyCode.Enabled = true;
                lblPartyCode.Font.Bold = true;
                imgbtnPartyCode.Enabled = true;
                txtPartyCode.ReadOnly = false;


                rqfvPartyName.Enabled = false;
                rqfvDetailPartyName.Enabled = false;
                lblPartyName.Font.Bold = false;
                txtPartyName.ReadOnly = true;

                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoicePayment_Employee_EarningCategory, false, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }

            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt))
            {
                rqfvPartyCode.Enabled = false;
                rqfvDetailPartyCode.Enabled = false;
                lblPartyCode.Font.Bold = false;
                txtPartyCode.ReadOnly = true;
                imgbtnPartyCode.Enabled = false;
                hdfPartyID.Value = "";
                txtPartyCode.Text = "";
                txtPartyDescription.Text = "";


                rqfvPartyName.Enabled = false;
                rqfvDetailPartyName.Enabled = false;
                lblPartyName.Font.Bold = false;
                txtPartyName.ReadOnly = true;
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoicePayment_Employee_ProcessCategory, false, false);
                cmbInvoiceSubCategory.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt).ToString();
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == 0)
            {
                rqfvPartyCode.Enabled = false;
                rqfvDetailPartyCode.Enabled = false;
                lblPartyCode.Font.Bold = false;
                txtPartyCode.ReadOnly = true;
                imgbtnPartyCode.Enabled = false;
                hdfPartyID.Value = "";
                txtPartyCode.Text = "";
                txtPartyDescription.Text = "";


                rqfvPartyName.Enabled = false;
                rqfvDetailPartyName.Enabled = false;
                lblPartyName.Font.Bold = false;
                txtPartyName.ReadOnly = true;

                cmbInvoiceSubCategory.Items.Clear();
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
            }

            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_Payment))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, objLogin_Information.LoginLanguageID, true);
                cmbInvoiceSubCategory.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice).ToString();
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                Set_Attribute_ForInvoiceSubCategory(false);

            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote_WOI))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote_WOI, objLogin_Information.LoginLanguageID, false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
                Set_Attribute_ForInvoiceSubCategory(false);

            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
            {
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others, objLogin_Information.LoginLanguageID, false);
                lnkbtnCostCenterDetail.Enabled = false;
                 Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }


            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_CreditNotePayment))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_CreditNotePayment, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }

            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }

            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment))
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyCode.Enabled = true;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;

                    rqfvPartyName.Enabled = false;
                    rqfvDetailPartyName.Enabled = false;
                    lblPartyName.Font.Bold = false;
                    txtPartyName.ReadOnly = true;
                }
                else
                {
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyCode.Enabled = false;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.ReadOnly = true;

                    rqfvPartyName.Enabled = true;
                    rqfvDetailPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    txtPartyName.ReadOnly = false;
                }
                cmbInvoiceSubCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, objLogin_Information.LoginLanguageID, false);
                Set_Attribute_ForInvoiceSubCategory(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }
            }


            //else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) && Convert.ToInt32(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_Payment))
            //{
            //    if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            //    {
            //        rqfvPartyCode.Enabled = true;
            //        rqfvDetailPartyCode.Enabled = true;
            //        lblPartyCode.Font.Bold = true;
            //        txtPartyCode.ReadOnly = false;

            //        rqfvPartyName.Enabled = false;
            //        rqfvDetailPartyName.Enabled = false;
            //        lblPartyName.Font.Bold = false;
            //        txtPartyName.ReadOnly = true;
            //    }
            //    else
            //    {
            //        rqfvPartyCode.Enabled = false;
            //        rqfvDetailPartyCode.Enabled = false;
            //        lblPartyCode.Font.Bold = false;
            //        txtPartyCode.ReadOnly = true;

            //        rqfvPartyName.Enabled = true;
            //        rqfvDetailPartyName.Enabled = true;
            //        lblPartyName.Font.Bold = true;
            //        txtPartyName.ReadOnly = false;
            //    }
            //    if (varSetFocus == true)
            //    {                    
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
            //    }
            //    Set_Attribute_ForInvoiceSubCategory(false);

            //}
            else
            {
                cmbInvoiceSubCategory.Items.Clear();
                txtInvoiceNoFrom.Attributes.Remove("onkeydown");
                txtInvoiceNoTo.Attributes.Remove("onkeydown");
                imgbtnInvoiceNoFrom.Enabled = false;
                imgbtnInvoiceNoTo.Enabled = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                }
            }

            ViewState["SupplierAdvance"] = cmbInvoiceCategory.SelectedValue;
        }
        protected void cmbPartyNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPartyNature.SelectedValue != "" && grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_PartyNature"] = true;
                return;
            }
            SetPartyNatureControls(true, true);
            Set_Focus_To_Next_Control(cmbPartyNature);
        }
        private void SetPartyNatureControls(bool varSetFocus, bool varFromSelectedIndexChanged)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPartyCode, txtPartyCode.ID, imgbtnPartyCode.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPartyName, txtPartyName.ID, imgbtnPartyName.ID, "", 0, "");

                cmbOneTimeRegular.Enabled = true;
                txtPartyCode.ReadOnly = false;
                imgbtnPartyCode.Enabled = true;
                rqfvPartyCode.Enabled = true;
                rqfvDetailPartyCode.Enabled = true;
                lblPartyCode.Font.Bold = true;
                lblSalesMan.Font.Bold = false;
                rqfvSalesManCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoicePayment_Supplier_Category, false, true);
                if (varFromSelectedIndexChanged == true)
                {
                    cmbInvoiceCategory.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_Payment).ToString();
                    cmbInvoiceSubCategory.Items.Clear();
                    SetInvoiceCategoryControls(false);
                }

                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                }

            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtPartyCode, txtPartyCode.ID, imgbtnPartyCode.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtPartyName, txtPartyName.ID, imgbtnPartyName.ID, "", 0, "");


                cmbOneTimeRegular.Enabled = true;
                txtPartyCode.ReadOnly = false;
                imgbtnPartyCode.Enabled = true;
                rqfvPartyCode.Enabled = true;
                rqfvDetailPartyCode.Enabled = true;
                lblPartyCode.Font.Bold = true;

                lblSalesMan.Font.Bold = true;
                rqfvSalesManCode.Enabled = true;
                cmbCurrency.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoicePayment_Customer_Category, false, true);
                if (varFromSelectedIndexChanged == true)
                {
                    cmbInvoiceCategory.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_CreditNotePayment).ToString();
                    cmbInvoiceSubCategory.Items.Clear();
                    SetInvoiceCategoryControls(false);
                }


                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                }
            }
            //else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
            //{
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtPartyCode, txtPartyCode.ID, imgbtnPartyCode.ID, "", 0, "");
            //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtPartyName, txtPartyName.ID, imgbtnPartyName.ID, "", 0, "");

            //    cmbOneTimeRegular.Enabled = true;
            //    lnkbtnCostCenterDetail.Enabled = false;
            //    txtPartyCode.ReadOnly = false;
            //    imgbtnPartyCode.Enabled = true;
            //    rqfvPartyCode.Enabled = true;
            //    rqfvDetailPartyCode.Enabled = true;
            //    lblPartyCode.Font.Bold = true;

            //    lblSalesMan.Font.Bold = true;
            //    rqfvSalesManCode.Enabled = true;

            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoiceReceipt_Customer_SundryPaymentCategory, false, true);
            //    if (Convert.ToInt16(cmbInvoiceCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbInvoiceCategory.SelectedValue) == 0)
            //    {
            //        cmbInvoiceCategory.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_Payment).ToString();
            //    }
            //    cmbInvoiceSubCategory.Items.Clear();

            //    if (varSetFocus == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
            //    }
            //}
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtPartyCode, txtPartyCode.ID, imgbtnPartyCode.ID, "", 0, "");

                cmbOneTimeRegular.Enabled = false;
                lblPartyName.Font.Bold = false;
                txtPartyName.ReadOnly = true;
                imgbtnPartyName.Enabled = false;
                cmbOneTimeRegular.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)).ToString();
                SetOneTimeRegularControls(true);
                lblPartyCode.Font.Bold = true;

                lblSalesMan.Font.Bold = false;
                rqfvSalesManCode.Enabled = false;
                cmbCurrency.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoicePayment_Employee_PaymentCategory, false, true);
                if (varFromSelectedIndexChanged == true)
                {
                    cmbInvoiceCategory.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt).ToString();
                    cmbInvoiceSubCategory.Items.Clear();
                    SetInvoiceCategoryControls(false);
                }

                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                }


            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
            {
                cmbOneTimeRegular.Enabled = false;
                cmbInvoiceCategory.Items.Clear();
                cmbOneTimeRegular.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)).ToString();
                SetOneTimeRegularControls(true);
                txtPartyCode.ReadOnly = true;
                imgbtnPartyCode.Enabled = false;
                rqfvPartyCode.Enabled = false;
                rqfvDetailPartyCode.Enabled = false;
                lblPartyCode.Font.Bold = false;
                txtPartyCode.Text = "";
                txtPartyDescription.Text = "";
                hdfPartyID.Value = "";
                lblSalesMan.Font.Bold = false;
                rqfvSalesManCode.Enabled = false;
                cmbCurrency.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoiceCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.InvoicePayment_Others_PaymentCategory, false, false);
                //Set_Attribute_ForInvoiceSubCategory(false);
                SetInvoiceCategoryControls(false);
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                }

            }
            else
            {
                if (txtPartyCode.Text != "")
                {
                    txtPartyCode.Attributes.Remove("onkeydown");
                    txtPartyCode.Text = "";
                    txtPartyDescription.Text = "";
                    hdfPartyID.Value = "";
                }

                else if (txtPartyName.Text != "")
                {
                    txtPartyName.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPartyName.ID, cmbPartyNature.ID, true);
                }
                cmbOneTimeRegular.Enabled = true;
                cmbInvoiceSubCategory.Items.Clear();
                cmbInvoiceCategory.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
            }
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPartyCode.ID, cmbPartyNature.ID, true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPartyName.ID, cmbPartyNature.ID, true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbInvoiceSubCategory.ID, cmbPartyNature.ID, true);
            ViewState["PartyNature"] = cmbPartyNature.SelectedValue;

            Set_Focus_To_Next_Control(cmbPartyNature);
        }

        protected void cmbOneTimeRegular_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPartyNature.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbPartyNature.SelectedValue == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                cmbOneTimeRegular.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                return;
            }
            if (cmbOneTimeRegular.SelectedValue != "" && grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OneTimeRegular"] = true;
                return;
            }
            else
            {
                SetOneTimeRegularControls(true);
            }
        }
        private void SetOneTimeRegularControls(bool varSetFocus)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbOneTimeRegular.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOneTimeRegular.SelectedValue != "")
            {
                if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtPartyName.ReadOnly = false;
                    imgbtnPartyName.Enabled = true;
                    lblPartyName.Font.Bold = true;
                    lblPartyCode.Font.Bold = false;
                    imgbtnPartyCode.Enabled = false;
                    txtPartyCode.Text = "";
                    txtPartyDescription.Text = "";
                    hdfPartyID.Value = "";
                    txtPartyCode.ReadOnly = true;
                    rqfvPartyName.Enabled = true;
                    rqfvPartyCode.Enabled = false;
                    rqfvDetailPartyName.Enabled = true;
                    rqfvDetailPartyCode.Enabled = false;
                    if (varSetFocus == true)
                    {
                        if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
                        }
                    }

                }
                else
                {
                    txtPartyName.ReadOnly = true;
                    imgbtnPartyName.Enabled = false;
                    txtPartyName.Text = "";
                    lblPartyName.Font.Bold = false;
                    lblPartyCode.Font.Bold = true;
                    imgbtnPartyCode.Enabled = true;
                    txtPartyCode.ReadOnly = false;
                    rqfvPartyName.Enabled = false;
                    rqfvPartyCode.Enabled = true;
                    rqfvDetailPartyName.Enabled = false;
                    rqfvDetailPartyCode.Enabled = true;
                    if (varSetFocus == true)
                    {
                        if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                        }
                    }


                }
            }
            else
            {
                txtPartyName.ReadOnly = true;
                imgbtnPartyName.Enabled = false;
                lblPartyName.Font.Bold = false;
                lblPartyCode.Font.Bold = false;
                imgbtnPartyCode.Enabled = false;
                txtPartyName.Text = "";
                txtPartyCode.Text = "";
                txtPartyDescription.Text = "";
                hdfPartyID.Value = "";
                txtPartyCode.ReadOnly = true;
                rqfvPartyName.Enabled = false;
                rqfvPartyCode.Enabled = false;
                rqfvDetailPartyName.Enabled = false;
                rqfvDetailPartyCode.Enabled = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                }
            }
        }


        protected void txtPartyName_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdInvoiceDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_PartyName"] = true;
                return;
            }

            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPartyName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPartyName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtPartyName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
                txtPartyName.Text = My_DataRow["SupplierName"].ToString();
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtPartyName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPartyName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtPartyName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
                txtPartyName.Text = My_DataRow["CustomerName"].ToString();
            }

            if (txtPartyName.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
            }
            else
            {
                Set_Focus_To_Next_Control(txtPartyName);
            }
            ViewState["PartyName"] = txtPartyName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdInvoiceDetail.Items.Count > 0 && Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Currency"] = true;
                return;
            }

            if (hdfBankID.Value != "")
            {
                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
            }
            else if (hdfCashID.Value != "")
            {
                hdfCashID.Value = "";
                txtCashCode.Text = "";
                txtCashDescription.Text = "";
            }
            currencyChange();
            ViewState["Currency"] = cmbCurrency.SelectedValue;

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                }
                else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
            }
            else if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }


        }

        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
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
                txtExchangeRate.ReadOnly = false;
            }
        }
        protected void imgbtnPartyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPartyCode_TextChanged(sender, e);
        }

        protected void txtPartyCode_TextChanged(object sender, EventArgs e)
        {

            if (grdInvoiceDetail.Items.Count > 0 && hdfPartyID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_PartyCode"] = true;
                return;
            }

            if (hdfOrganizationunitID.Value == "")
            {
                txtPartyCode.Text = "";
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (Convert.ToInt16(cmbPartyNature.SelectedValue == "" ? "0" : cmbPartyNature.SelectedValue) == 0)
            {
                txtPartyCode.Text = "";
                ajxmngr.Alert("Please Select Party nature.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPartyNature);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPartyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPartyCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtPartyCode.Text.Trim(), false, true, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                if (Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"]) != 0)
                {
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    currencyChange();
                }
                if (hdfPartyID.Value == "")
                { cmbCurrency.Enabled = false; }
                else
                { cmbCurrency.Enabled = true; }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtPartyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPartyCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtPartyCode.Text.Trim(), 0, 0, 0, 0, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtPartyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPartyCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtPartyCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                if (Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"]) != 0)
                {
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    currencyChange();
                }
            }
            else if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtPartyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPartyCode.ID, out My_DataRow,
                objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationunitID.Value), objLogin_Information.LoginWarehouseID, 0, txtPartyCode.Text.Trim(), 0, 0, Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            }

            hdfPartyID.Value = My_DataRow["ID"].ToString();
            txtPartyCode.Text = My_DataRow["Code"].ToString();
            txtPartyDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            ViewState["ImageButtonClicked"] = false;


            if (My_DataRow["Code"].ToString() != "")
            {
                ViewState["PartyCode"] = txtPartyCode.Text;
                Set_Focus_To_Next_Control(txtPartyCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
            }
        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPaymentMode.Items.Clear();
            dtpInstrumentDate.SelectedDate = null;
            paymentMode();
            SetPaymentModeControls(true);
            Set_Focus_To_Next_Control(cmbPaymentRoute);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_UpdateControl(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, true);
        }

        private void paymentMode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Atribute_For_Search_Component_And_Link_Window();
            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbPaymentMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbPaymentMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }


        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPaymentModeControls(true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, true);
        }

        private void SetPaymentModeControls(bool varSetFocus)
        {
            if (cmbPaymentMode.SelectedValue != "" && cmbPaymentMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;
                    rqfvCaseDetail.Enabled = true;
                    rqfvBankDetail.Enabled = false;

                    lblInstrumentNumber.Font.Bold = false;
                    lblInstrumentDate.Font.Bold = false;
                    lblCashCode.Font.Bold = true;
                    lblBank.Font.Bold = false;
                    txtBankCode.ReadOnly = true;
                    imgbtnBankCode.Enabled = false;
                    txtCashCode.ReadOnly = false;
                    imgbtnCashCode.Enabled = true;
                    txtBankCode.Text = "";
                    txtBank.Text = "";
                    hdfBankID.Value = "";
                    txtInstrumentNumber.Text = "";
                    dtpInstrumentDate.SelectedDate = null;
                    txtInstrumentNumber.ReadOnly = true;
                    dtpInstrumentDate.Enabled = false;

                    txtBankCharges.Text = "";
                    txtBankCharges.Enabled = false;

                    txtNetPayment.Text = txtAmount.Text;
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                }
                else
                {
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        rqfvInstrumentNumber.Enabled = false;
                        rqfvInstrumentDate.Enabled = false;

                        lblInstrumentNumber.Font.Bold = false;
                        lblInstrumentDate.Font.Bold = false;

                        txtInstrumentNumber.Text = "";
                        dtpInstrumentDate.SelectedDate = null;
                        txtInstrumentNumber.ReadOnly = true;
                        dtpInstrumentDate.Enabled = false;

                        rqfvCaseDetail.Enabled = false;
                        rqfvBankDetail.Enabled = true;

                        lblCashCode.Font.Bold = false;
                        lblBank.Font.Bold = true;
                        txtBankCode.ReadOnly = false;
                        imgbtnBankCode.Enabled = true;
                        txtCashCode.ReadOnly = true;
                        imgbtnCashCode.Enabled = false;
                        txtCashCode.Text = "";
                        txtCashDescription.Text = "";
                        hdfCashID.Value = "";

                    }
                    else
                    {
                        rqfvInstrumentNumber.Enabled = true;
                        rqfvInstrumentDate.Enabled = true;

                        lblInstrumentNumber.Font.Bold = true;
                        lblInstrumentDate.Font.Bold = true;

                        lblCashCode.Font.Bold = false;
                        lblBank.Font.Bold = true;
                        txtBankCode.ReadOnly = false;
                        imgbtnBankCode.Enabled = true;
                        txtCashCode.ReadOnly = true;
                        imgbtnCashCode.Enabled = false;
                        txtCashCode.Text = "";
                        txtCashDescription.Text = "";
                        hdfCashID.Value = "";
                        txtInstrumentNumber.ReadOnly = false;
                        dtpInstrumentDate.Enabled = true;
                        txtAdjustmentAmount.Text = "";
                        txtTotalDiscountAmount.Text = "";
                    }
                    //Set_MultiLanguage_Attribute(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.InvoicePaymentReceipt_PaymentMode));
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                    txtNetPayment.Text = Convert.ToString(Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBankCharges.Text));
                    txtBankCharges.Enabled = true;
                }
            }
            else
            {
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                rqfvCaseDetail.Enabled = false;
                rqfvBankDetail.Enabled = false;

                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                lblCashCode.Font.Bold = false;
                lblBank.Font.Bold = false;
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtAmount.Text = "";
                txtInstrumentNumber.ReadOnly = true;
                dtpInstrumentDate.Enabled = false;
                txtAdjustmentAmount.Text = "";
                txtTotalDiscountAmount.Text = "";
                txtBankCode.ReadOnly = true;
                imgbtnBankCode.Enabled = false;
                txtCashCode.ReadOnly = true;
                imgbtnCashCode.Enabled = false;
                txtCashCode.Text = "";
                txtCashDescription.Text = "";
                hdfCashID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
                hdfBankID.Value = "";
                txtBankCharges.Enabled = false;
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
            }
        }



        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"];

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceDetail.PageSize * grdInvoiceDetail.CurrentPageIndex) + i][pconst_grdInvoiceDetail_Select] = (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[(grdInvoiceDetail.PageSize * grdInvoiceDetail.CurrentPageIndex) + i][pconst_grdInvoiceDetail_Amount] = (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_Amount].Controls[0] as TextBox).Text);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[(grdInvoiceDetail.PageSize * grdInvoiceDetail.CurrentPageIndex) + i][pconst_grdInvoiceDetail_AdjustedAmount] = (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_AdjustedAmount].Controls[0] as TextBox).Text);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[(grdInvoiceDetail.PageSize * grdInvoiceDetail.CurrentPageIndex) + i][pconst_grdInvoiceDetail_TotalBillDiscountAmount] = (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_TotalBillDiscountAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_TotalBillDiscountAmount].Controls[0] as TextBox).Text);
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[(grdInvoiceDetail.PageSize * grdInvoiceDetail.CurrentPageIndex) + i][pconst_grdInvoiceDetail_Remark] = (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_Remark].Controls[0] as TextBox).Text;
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[(grdInvoiceDetail.PageSize * grdInvoiceDetail.CurrentPageIndex) + i][pconst_grdInvoiceDetail_Remark1] = (grdInvoiceDetail.Items[i][pconst_grdInvoiceDetail_Remark1].Controls[0] as TextBox).Text;

                        }
                    }
                }
                ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        //>>>>

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });



            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), (ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                    }
                    break;
                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.CallingCodeBehindEvent:
                    {
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceDetail_Row"];
                        if (e1 != null)
                        {
                            txtCalculateAmount(sender, e);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID, false);
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtInvoiceNo.Text = ViewState["InvoicePaymentNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["InvoicePaymentNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoicePaymentNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["InvoicePaymentNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoicePaymentNo"];
                                }
                            }
                            ViewState["InvoicePaymentNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtTotalAmount.Text = "";
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {

                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PartyNature"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                cmbInvoiceSubCategory.Items.Clear();
                                SetPartyNatureControls(false, true);
                                txtPartyCode.Attributes.Remove("onkeydown");
                                txtPartyCode.Text = "";
                                txtPartyDescription.Text = "";
                                txtPartyName.Text = "";
                                hdfPartyID.Value = "";
                                if (Convert.ToInt16(cmbPartyNature.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                                {
                                    cmbOneTimeRegular.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                }

                                SetOneTimeRegularControls(false);
                                if (Convert.ToInt16(cmbPartyNature.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Others))
                                {
                                    txtPartyCode.ReadOnly = true;
                                    imgbtnPartyCode.Enabled = false;
                                    rqfvPartyCode.Enabled = false;
                                    rqfvDetailPartyCode.Enabled = false;
                                    lblPartyCode.Font.Bold = false;
                                    txtPartyCode.Text = "";
                                    txtPartyDescription.Text = "";
                                    hdfPartyID.Value = "";
                                }
                            }
                            else
                            {
                                cmbPartyNature.SelectedValue = ViewState["PartyNature"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbPartyNature.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_PartyNature"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.Rebind();
                                hdfBankID.Value = "";
                                hdfCashID.Value = "";
                                txtBankCode.Text = "";
                                txtBank.Text = "";
                                txtCashCode.Text = "";
                                txtCashDescription.Text = "";
                                cmbCurrency_SelectedIndexChanged(sender, e);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCashCode.ID, false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtBankCode.ID, false);

                            }
                            else
                            {
                                cmbCurrency.SelectedValue = ViewState["Currency"].ToString();
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                            ViewState["ConfirmationPostBack_Currency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID, false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierAdvance"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtTotalAmount.Text = "";
                                cmbInvoiceSubCategory.Items.Clear();
                                SetInvoiceCategoryControls(false);
                            }
                            else
                            {
                                cmbInvoiceCategory.SelectedValue = ViewState["SupplierAdvance"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceCategory);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbInvoiceCategory.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_SupplierAdvance"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PartyName"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPartyName.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtTotalAmount.Text = "";
                                txtPartyName_TextChanged(sender, e);
                            }
                            else
                            {
                                txtPartyName.Text = ViewState["PartyName"].ToString();
                            }
                            ViewState["ConfirmationPostBack_PartyName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PartyCode"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPartyCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtTotalAmount.Text = "";
                                txtPartyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtPartyCode.Text = ViewState["PartyCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_PartyCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OneTimeRegular"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                                (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceDetail.DataSource = ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet;
                                grdInvoiceDetail.Rebind();
                                txtTotalAmount.Text = "";
                                cmbOneTimeRegular_SelectedIndexChanged(sender, e);
                            }
                            else
                            {

                                cmbOneTimeRegular.SelectedValue = ViewState["OneTimeRegular"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbOneTimeRegular.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_OneTimeRegular"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationunitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationunitdescription);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationunitID.Value != "")
                                                {
                                                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingTypeDescription.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtOrganizationUnitCode2.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID2);
                                                varControlArrayList.Add(txtOrganizationUnitCode2);
                                                varControlArrayList.Add(txtOrganizationUnitDescription2);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID2.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoiceSubCategory);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode2);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCashCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCashID);
                                                varControlArrayList.Add(txtCashCode);
                                                varControlArrayList.Add(txtCashDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfCashID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtCashCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankID);
                                                varControlArrayList.Add(txtBankCode);
                                                varControlArrayList.Add(txtBank);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfBankID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtBankCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPartyCode.ID)
                                            {
                                                varControlArrayList.Add(hdfPartyID);
                                                varControlArrayList.Add(txtPartyCode);
                                                varControlArrayList.Add(txtPartyDescription);
                                                varControlArrayList.Add(cmbCurrency);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                if (hdfPartyID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                                }
                                                else
                                                {
                                                    ViewState["PartyCode"] = txtPartyCode.Text;
                                                    cmbCurrency.Enabled = false;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);

                                                }
                                                if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                                                }
                                                currencyChange();
                                                ViewState["Currency"] = cmbCurrency.SelectedValue;
                                                hdfSoftwareSubComponentID.Value = "";
                                            }
                                            if (varSearchComponent[2].ToString() == txtPartyName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtPartyName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtPartyName.Text == "")
                                                {
                                                    ViewState["PartyName"] = txtPartyName.Text.ToString();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPartyCode.ID)
                                            {
                                                varControlArrayList.Add(hdfPartyID);
                                                varControlArrayList.Add(txtPartyCode);
                                                varControlArrayList.Add(txtPartyDescription);
                                                varControlArrayList.Add(cmbCurrency);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfPartyID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                                }
                                                else
                                                {
                                                    ViewState["PartyCode"] = txtPartyCode.Text;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);

                                                }
                                                if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                                                }
                                                currencyChange();
                                                ViewState["Currency"] = cmbCurrency.SelectedValue;
                                                hdfSoftwareSubComponentID.Value = "";

                                            }
                                            if (varSearchComponent[2].ToString() == txtPartyName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtPartyName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtPartyName.Text == "")
                                                {
                                                    ViewState["PartyName"] = txtPartyName.Text.ToString();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TCustomerAdvance_Return:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceNoFromID);
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(hdfInvoiceNoToReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtInvoiceNoFrom.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtInvoiceNoTo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TRentRefund:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContractDepositReturn:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                //varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                //varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPartyCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPartyID);
                                                varControlArrayList.Add(txtPartyCode);
                                                varControlArrayList.Add(txtPartyDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                if (hdfPartyID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtPartyCode);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtSalesManCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalesManID);
                                                varControlArrayList.Add(txtSalesManCode);
                                                varControlArrayList.Add(txtSalesMan);
                                                ViewState["SalesMan"] = txtSalesManCode.Text.Trim();
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //**BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfSalesManID.Value != "")
                                                {
                                                    Set_Focus_To_Next_Control(txtSalesManCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesManCode);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoFromReferenceID);
                                                varControlArrayList.Add(txtInvoiceNoFrom);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoFromReferenceID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoFrom);
                                                }
                                            }
                                            else if (varSearchComponent[2].ToString() == txtInvoiceNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(hdfInvoiceNoToID);
                                                varControlArrayList.Add(txtInvoiceNoTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                if (hdfInvoiceNoToID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceAmountFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNoTo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtInvoiceNo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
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
                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtReversalNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                if (txtReversalNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            hdfSearchComponent.Value = "";
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOneTimeRegular.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOneTimeRegular);
                return;
            }
            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfPartyID.Value == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyCode);
                return;
            }
            if (Convert.ToByte(cmbOneTimeRegular.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtPartyName.Text.Trim() == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPartyName);
                return;
            }
            if (txtAmount.Text == "")
            {
                ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment) + "," + Convert.ToInt32(ViewState["InvoicePaymentID"]) + "," + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtPartyCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtPartyDescription.Text.Trim() == "" ? txtPartyName.Text.Trim() : txtPartyDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())) + "',0,false)", true);
        }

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
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpInvoiceDate.ID)
        //    {
        //        calInvoiceDate.VisibleDate = varDate;
        //        calInvoiceDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReferenceEntryDate.ID)
        //    {
        //        calReferenceEntryDate.VisibleDate = varDate;
        //        calReferenceEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpInvoiceDueDateFrom.ID)
        //    {
        //        calInvoiceDueDateFrom.VisibleDate = varDate;
        //        calInvoiceDueDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpInvoiceDueDateTo.ID)
        //    {
        //        calInvoiceDueDateTo.VisibleDate = varDate;
        //        calInvoiceDueDateTo.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpInstrumentDate.ID)
        //    {
        //        calInstrumentDate.VisibleDate = varDate;
        //        calInstrumentDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpInvoiceDateFrom.ID)
        //    {
        //        calInvoiceDateFrom.VisibleDate = varDate;
        //        calInvoiceDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpInvoiceDateTo.ID)
        //    {
        //        calInvoiceDateTo.VisibleDate = varDate;
        //        calInvoiceDateTo.SelectedDate = varDate;
        //    }
        //}

        //protected void calInvoiceDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInvoiceDate);
        //}

        //protected void calReferenceEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReferenceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReferenceEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReferenceEntryDate);
        //}

        //protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInstrumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInstrumentDate);
        //}

        //protected void calInvoiceDueDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDueDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDueDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInvoiceDueDateFrom);
        //}

        //protected void calInvoiceDueDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDueDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDueDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInvoiceDueDateTo);
        //}

        //protected void calInvoiceDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInvoiceDateFrom);
        //}

        //protected void calInvoiceDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInvoiceDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInvoiceDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpInvoiceDateTo);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReversalDate);
        //}

        protected void btnAutoAdjust_Click(object sender, EventArgs e)
        {

            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtAmount.Text == "")
                {
                    ajxmngr.Alert((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                    return;
                }
                if (grdInvoiceDetail.Items.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return;
                }

                SQL_MyDataSet_Detail_Information = (ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] as DataSet);
                decimal varAdjustedAmount = 0, varBalanceCanBeAdjust = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Select] = false;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount];
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) > varAdjustedAmount)
                    {
                        if (varBalanceCanBeAdjust > 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount] = varBalanceCanBeAdjust - (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount])) < 0 ? varBalanceCanBeAdjust : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount];
                        }
                        else
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount]) > Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) ? Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) : Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_RefDocBalanceAmount]);
                        }

                        varAdjustedAmount = varAdjustedAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Amount]);
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceDetail_Select] = true;
                        varBalanceCanBeAdjust = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) - varAdjustedAmount;
                    }
                }
                txtTotalAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAdjustedAmount.ToString());
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["PM_ACC_TInvoicePayment_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                grdInvoiceDetail.Rebind();
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAutoAdjust);
            }

        }
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, txtInvoiceNo.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment_reversal);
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
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varReturnValue = 0;
            decimal varPaymentLimit = 0;
            string varErrormessage = "";
            varErrormessage = objWS_Account.PM_ACC_TInvoicePayment_SavingValidations_Reverse_delete(Convert.ToInt32(ViewState["InvoicePaymentID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out varPaymentLimit, out varErrormessage);

            //switch (varReturnValue)
            //{

            //    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
            //            return;
            //        }
            //    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed:
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed]["Description"].ToString() + varPaymentLimit);
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
            //            return;
            //        }
            //}
            if (varErrormessage != "")
            {
                ajxmngr.Alert(varErrormessage);
                return;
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PM_ACC_TInvoicePayment_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows.Count;
                    int varInvoicePaymentID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[pvarDataSet_RowCounter]["InvoicePaymentID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TInvoicePaymentDetail].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PM_ACC_TInvoicePayment_Delete(varInvoicePaymentID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PM_ACC_TInvoicePayment_DataSet"] = Sql_MyDataSet;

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
                    ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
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


        protected void dtpInvoiceDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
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
            if (dtpInvoiceDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment), Convert.ToInt32(objLogin_Information.LoginUserID), dtpInvoiceDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
            }
        }








    }
}

