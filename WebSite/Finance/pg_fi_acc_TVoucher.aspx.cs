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
using System.Net;
using System.Web.Script.Serialization;
using System.Text;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_TVoucher : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TVoucher = 0;
        const byte pconstDataSet_Table_FI_aa_tjournalvoucherdetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Reports objWS_Report;
        //  WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdJournalVoucherDetailInformation_Edit = "Edit";
        const string pconst_grdJournalVoucherDetailInformation_Delete = "Delete";
        const string pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID = "JournalVoucherDetailID";
        const string pconst_grdJournalVoucherDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJournalVoucherDetailInformation_JournalVoucherID = "JournalVoucherID";        //added by sudhir 
        const string pconst_grdJournalVoucherDetailInformation_PartyNature = "PartyNature";
        const string pconst_grdJournalVoucherDetailInformation_ReceiptCategory = "ReceiptCategory";
        const string pconst_grdJournalVoucherDetailInformation_PartyID = "PartyID";
        const string pconst_grdJournalVoucherDetailInformation_InvoiceNo = "InvoiceNo";
        const string pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdJournalVoucherDetailInformation_RefDocID = "RefDocID";
        const string pconst_grdJournalVoucherDetailInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdJournalVoucherDetailInformation_RefDocNo = "RefDocNo";

        const string pconst_grdJournalVoucherDetailInformation_SupplierInvNo1 = "SupplierInvNo1";
        const string pconst_grdJournalVoucherDetailInformation_SupplierInvDate1 = "SupplierInvDate1";

        const string pconst_grdJournalVoucherDetailInformation_SupplierInvNo = "SupplierInvNo";
        const string pconst_grdJournalVoucherDetailInformation_SupplierInvDate = "SupplierInvDate";
        const string pconst_grdJournalVoucherDetailInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount = "RefDocBalanceAmount";        //End 
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdJournalVoucherDetailInformation_DebitCreditID = "DebitCreditID#";
        const string pconst_grdJournalVoucherDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdJournalVoucherDetailInformation_Currency = "Currency";
        const string pconst_grdJournalVoucherDetailInformation_Amount = "Amount#";
        const string pconst_grdJournalVoucherDetailInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdJournalVoucherDetailInformation_BaseAmount = "BaseAmount";
        const string pconst_grdJournalVoucherDetailInformation_PaymentModeID = "PaymentModeID";
        const string pconst_grdJournalVoucherDetailInformation_PaymentMode = "PaymentMode";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentNumber = "InstrumentNumber";
        const string pconst_grdJournalVoucherDetailInformation_InstrumentDate = "InstrumentDate";
        const string pconst_grdJournalVoucherDetailInformation_MICRno = "MICRno";
        const string pconst_grdJournalVoucherDetailInformation_BankName = "BankName";
        const string pconst_grdJournalVoucherDetailInformation_BankDate = "BankDate";
        const string pconst_grdJournalVoucherDetailInformation_CostCenter = "CostCenter";

        const string pconst_grdJournalVoucherDetailInformation_IsPDC = "IsPDC";
        const string pconst_grdJournalVoucherDetailInformation_Remark = "Remark";
        const string pconst_grdJournalVoucherDetailInformation_Remark1 = "Remark1";
        const string pconst_grdJournalVoucherDetailInformation_Hidden_Amount = "Hidden_Amount";
        const string pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount = "Hidden_BaseAmount";
        const string pconst_grdJournalVoucherDetailInformation_Createdby = "Createdby";
        const string pconst_grdJournalVoucherDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdJournalVoucherDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJournalVoucherDetailInformation_ModificationDate = "ModificationDate";
        const string pconst_grdJournalVoucherDetailInformation_SupplierInvNo_Old = "SupplierInvNo_Old";


        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_JournalVoucherDetailID = 2;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_JournalVoucherID = 4;        //Added by sudhir 
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_PartyNature = 5;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptCategory = 6;        //End 
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountID = 7;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountCode = 8;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccount = 9;
        //Added by sudhir 
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_PartyID = 10;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_InvoiceNo = 11;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocSoftwareSubComponentID = 12;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocID = 13;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocReferenceID = 14;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocNo = 15;

        const int pconst_grdJournalVoucherDetailInformation_ColIndex_SupplierInvNo1 = 16;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_SupplierInvDate1 = 17;

        const int pconst_grdJournalVoucherDetailInformation_ColIndex_SupplierInvNo = 18;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_SupplierInvDate = 19;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocAmount = 20;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocBalanceAmount = 21;        //End 
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_DebitCreditID = 22;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CurrencyID = 23;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Currency = 24;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Amount = 25;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ExchangeRate = 26;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_BaseAmount = 27;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID = 28;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentMode = 29;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber = 30;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate = 31;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno = 32;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_BankName = 33;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate = 34;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_IsPDC = 35;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CostCenter = 36;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Remark = 37;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Remark1 = 38;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Hidden_Amount = 39;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Hidden_BaseAmount = 40;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Createdby = 41;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CreationDate = 42;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ModifyBy = 43;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ModificationDate = 44;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_SupplierInvNo_Old = 45;
        #endregion               

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingType.ErrorMessage = (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvVoucherno.ErrorMessage = (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvVoucherdate.ErrorMessage = (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvVoucherType.ErrorMessage = (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                //$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["FI_ACC_TVoucher_DataSet"] as DataSet) == null ? null : (ViewState["FI_ACC_TVoucher_DataSet"] as DataSet).Tables[pconstDataSet_Table_TVoucher]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TVoucher_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["VoucherID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["VoucherType"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["VoucherTypeSoftwareSubComponentID"].ToString();
                cmbVoucherType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["VoucherTypeSoftwareSubComponentID"].ToString();
                cmbVoucherType.Enabled = false;

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();
                btnAccountEffect.Visible = true;
                txtNumberingType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                txtVoucherno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherNo"].ToString();
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"].ToString());
                //<<rupesh

                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"]).ToString();
                //>>
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"].ToString());
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToInt16(cmbVoucherType.SelectedValue), false);
                txtDebitBaseamount.Text = Math.Round(BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false), 2, MidpointRounding.AwayFromZero).ToString();
                txtCreditbaseamount.Text = Math.Round(BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false), 2, MidpointRounding.AwayFromZero).ToString();
                //*** Screen wise changes

                hdfDocumentProcessID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["DocumentProcessID"].ToString();
                hdfSourceEntry.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["SourceEntry"].ToString();


                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                txtVoucherno1.ReadOnly = true;
                imgbtnVoucherNo1.Enabled = false;
                btnCopyFrom.Enabled = false;
                lblVoucher1.Font.Bold = false;
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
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
                Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TVoucher_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["VoucherTypeSoftwareSubComponentID"] = cmbVoucherType.SelectedValue;
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherNo"] = txtVoucherno.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"] = dtpVoucherdate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"] = dtpReferenceEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["DocumentProcessID"] = hdfDocumentProcessID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["SourceEntry"] = hdfSourceEntry.Value;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["FI_ACC_TVoucher_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

            }
            return varReturnVal;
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
                ViewState["VoucherID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                //cmbVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;  // Milind
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbVoucherType.Enabled = false;

                btnAccountEffect.Visible = false;
                dtpVoucherdate.Enabled = true;
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_Value_In_Controls();
                }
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
                //if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                //{
                //    hdfOrganizationUnitID.Value = "";
                //    txtOrganizationUnitCode.Text = "";
                //    txtOrganizationUnit.Text = "";
                //    txtOrganizationUnitCode.ReadOnly = false;
                //    imgbtnOrganizationUnit.Enabled = true;
                //}
                lnkbtnViewErrorDetails.Visible = false;
                cmbNumberingType.Items.Clear();
                cmbNumberingType.Enabled = true;

                txtNumberingType.Text = "";
                txtVoucherno.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtParticulars.Text = "";
                txtDebitBaseamount.Text = "";
                txtCreditbaseamount.Text = "";
                //*** Screen wise changes
                Set_Numbering_System_ViewState();

                dtpReferenceEntryDate.SelectedDate = null;
                dtpVoucherdate.SelectedDate = null;

                hdfDocumentProcessID.Value = "";
                hdfSourceEntry.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                ViewState["RefDocAmount"] = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                txtVoucherno1.Text = "";
                hdfVoucherNo1.Value = "";
                hdfReferenceID.Value = "";
                txtVoucherno1.ReadOnly = false;
                btnCopyFrom.Enabled = true;
                imgbtnVoucherNo1.Enabled = true;
                lblVoucher1.Font.Bold = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    SetDateCulture();
                    Set_Default_Value_In_Controls();
                    if (ViewState["SSCID"] != null && !ViewState["SSCID"].Equals("-1"))
                    {
                        ViewState["SSCID"] = Convert.ToInt16(Request.QueryString["SSCID"]);//rupesh
                        ViewState["VoucherType"] = ViewState["SSCID"].ToString();
                        cmbVoucherType.SelectedValue = ViewState["SSCID"].ToString();
                    }
                    else
                    {
                        ViewState["SSCID"] = Convert.ToInt16(Request.QueryString["SSCID"]);//rupesh
                        ViewState["VoucherType"] = ViewState["SSCID"].ToString();
                        cmbVoucherType.SelectedValue = ViewState["SSCID"].ToString();
                    }


                    cmbVoucherType_SelectedIndexChanged(null, null);

                    //cmbVoucherType_SelectedIndexChanged(null, null);
                }

                //  grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno;
                //  grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToInt16(cmbVoucherType.SelectedValue), false);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = null;
                hdfSearchComponent.Value = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_ACC_TVoucher_DataAdapter"] = null;
                ViewState["FI_ACC_TVoucher_DataSet"] = null;
                cmbVoucherType_SelectedIndexChanged(null, null);
                //BL_Common.Grid_Common_Function.Clear_Grid(grdJournalVoucherDetailInformation);
                //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJournalVoucherDetailInformation);
                //ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                //ViewState["FI_ACC_TVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                //grdJournalVoucherDetailInformation.Rebind();
                //if ((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Count > 0)
                //{
                //    (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Clear();
                //    grdJournalVoucherDetailInformation.Rebind();
                //    Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = null;
                //}
                //grdJournalVoucherDetailInformation.DataSource = (DataTable)ViewState["FI_ACC_TVoucher_Detail"];
                //grdJournalVoucherDetailInformation.DataBind();
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }

        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
               int varJournalVoucherID,
               int varReferenceID,
               bool varFromPageLoad,
               short varVoucherTypeSoftwareSubComponentID,
               bool varFromCopy
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdJournalVoucherDetailInformation);
                if (varJournalVoucherID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJournalVoucherDetailInformation);
                    ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["FI_ACC_TVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varJournalVoucherID == 0 && varFromPageLoad == false)
                {
                    (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["FI_ACC_TVoucher_Detail_Original"] = (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_TVoucher_Search_Detail_Information(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJournalVoucherID, varVoucherTypeSoftwareSubComponentID, 0);

                    int varCount = SQL_MyDataSet_Detail_Information.Tables[0].Select("BankDate is not null").Count();

                    if (varCount > 0)
                    {
                        dtpVoucherdate.Enabled = false;
                    }
                    else
                    {
                        dtpVoucherdate.Enabled = true;
                    }
                    ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["FI_ACC_TVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            try
            {

                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));
                //.. Allow Future Tran. Date Start
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpVoucherdate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReferenceEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), objLogin_Information.NullDate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //End
                if ((grdJournalVoucherDetailInformation.EditItems.Count != 0) || (grdJournalVoucherDetailInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, pconst_grdJournalVoucherDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJournalVoucherDetailInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], pconst_grdJournalVoucherDetailInformation_ColIndex_JournalVoucherDetailID, pconst_grdJournalVoucherDetailInformation_ColIndex_Delete, false,
                    pconst_grdJournalVoucherDetailInformation_ColIndex_PartyNature,
                    pconst_grdJournalVoucherDetailInformation_ColIndex_ReceiptCategory,
                     pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountID,
                     pconst_grdJournalVoucherDetailInformation_ColIndex_RefDocNo,
                     pconst_grdJournalVoucherDetailInformation_ColIndex_DebitCreditID,
                    pconst_grdJournalVoucherDetailInformation_ColIndex_CurrencyID
                    //,                    pconst_grdJournalVoucherDetailInformation_ColIndex_Amount
                    ) == false)
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                decimal vatDebit = 0;
                decimal varCredit = 0;
                decimal varTotalDebitCredit = 0;
                vatDebit = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                varCredit = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                varTotalDebitCredit = vatDebit - varCredit;

                if (varTotalDebitCredit != 0)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                // account checking for voucher
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                    {
                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_CurrencyID.Remove(pconst_grdJournalVoucherDetailInformation_CurrencyID.Length - 1)]),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount), 0,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID.Remove(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID.Length - 1)]),
                            Convert.ToDateTime(dtpVoucherdate.SelectedDate),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                        {
                            ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (
                            (
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_PartyNature].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_PartyNature].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) ||
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_PartyNature].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_PartyNature].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                            )
                             && (bool)ViewState["ScreenInEditMode"] == false)
                        {
                            decimal varAmount = new WS_DentaSoft.WS_Finance().Get_document_amount(
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].ToString()),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocID].ToString()),
                                  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].ToString()), 0,
                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocAmount].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_RefDocAmount].ToString()),
                                  0, 0, 0, 0, 0, objLogin_Information.NullDate);

                            if (varAmount > 0 && varAmount < Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"].ToString()))
                            {
                                ajxmngr.Alert("The given amount is more than Invoice balance Amount : " + varAmount);
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_Amount);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }


                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].ToString()) == 0 &&
                            (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"].ToString()) != "")
                        {
                            objWS_Finance = new WS_DentaSoft.WS_Finance();
                            var varBool = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherID"].ToString()), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString()), 0, (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"].ToString()), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                            if (varBool != "")
                            {
                                ajxmngr.Alert("Supplier Invoice Number already exists and it should be unique..");
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_SupplierInvNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"].ToString()) != (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo_Old"].ToString()))
                        {
                            objWS_Finance = new WS_DentaSoft.WS_Finance();
                            var varBool = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherID"].ToString()),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString()), 0, (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"].ToString()), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"]), Convert.ToInt32(cmbVoucherType.SelectedValue),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                            if (varBool != "")
                            {
                                ajxmngr.Alert("Supplier Invoice Number already exists and it should be unique..");
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_SupplierInvNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(1024))
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyNature"].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) ||
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice) ||
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                                {
                                    DateTime varInvoiceDate = (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate1"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDate1"]));
                                    DateTime varVoucherdate = Convert.ToDateTime(dtpVoucherdate.SelectedDate);
                                    if (varVoucherdate.Date < varInvoiceDate.Date)
                                    {
                                        ajxmngr.Alert("Reciept date can't be less than invoice date .. ! ");
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                    }
                }

                //  <<<<<<<<<<<cost center related validations

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                    {
                        int varCustomerDebitCreditNoteWOInvDetailID;
                        decimal varAmount;
                        varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID]);
                        varAmount = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1)]), 2);

                        bool varIsExist = false;
                        varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID.Remove(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID.Length - 1)]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        
                            if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables.Contains(i.ToString()) == false)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), Convert.ToInt32(ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);
                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0 && varIsExist == true)
                                    {
                                        ajxmngr.Alert("Please Provide Cost Center");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                                    {
                                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                            else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables.Contains(i.ToString()) == true)
                            {
                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0) && varIsExist == true)
                                    {
                                        ajxmngr.Alert("Please Provide Cost Center");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_Amount, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                    }
                }

               
                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(1024))
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Select("PartyNature in (12098,12097) and Delete = false ").Count() == 0)
                    {
                        ajxmngr.Alert("Atleast one Bank or Cash Detail is required for Customer Receipt.. !");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                //Code Added by rupesh
                string varErrorMsg = Delete_Confirm_From_DataSet_Grid((DataSet)ViewState["FI_ACC_TVoucher_Detail"]);
                if (varErrorMsg != "")
                {
                    ajxmngr.Alert(varErrorMsg);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //>>>>>>>>>>>>>>>>>>>>>>>
                //Repeated Row Validation
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
            int varJournalVoucherID,
            int varReferenceID,
            bool varFromPageLoad,
            short varVoucherTypeSoftwareSubComponentID,
            bool varFromCopy
           )
        {
            try
            {
                if (Search_Detail_Information(varJournalVoucherID, varReferenceID, varFromPageLoad, varVoucherTypeSoftwareSubComponentID, varFromCopy) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJournalVoucherDetailInformation.DataSource = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                    grdJournalVoucherDetailInformation.VirtualItemCount = (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdJournalVoucherDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    GridEditableItem item = (GridEditableItem)e.Item;
                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == 0)
                        {
                            varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_PartyNature;
                            Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox));
                            e.Canceled = true;
                        }

                        if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                        {
                            if ((item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text == "")
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo1;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox));
                                e.Canceled = true;
                            }

                            if ((item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate == null)
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate1;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                        }

                        if (e.Canceled == false && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != 0
                            && (item[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text == "")
                        {
                            if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvanceAdjustment))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != 0
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceAdjustment))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_RefDocNo;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                e.Canceled = true;
                            }
                        }

                        //if ((item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Text == "")
                        //{
                        //    if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                        //        && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //    else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                        //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //    else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                        //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //    else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                        //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //    else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != 0
                        //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //    else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)
                        //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(7114))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //    else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)
                        //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(12010))
                        //    {
                        //        varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvNo;
                        //        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                        //        e.Canceled = true;
                        //    }
                        //}
                        //else 
                        if ((item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate == null)
                        {
                            if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                                && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)
                                || Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                            //else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                            //    && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceAdjustment))
                            //{
                            //    varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                            //    Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                            //    e.Canceled = true;
                            //}
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C) ||
                            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D).ToString())
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C)
                            || Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvanceAdjustment))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0 " : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != 0
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0 " : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(7114))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                            else if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0 " : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)
                            && Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(12010))
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_SupplierInvDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                e.Canceled = true;
                            }
                        }
                        if ((Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)
                            || Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail))
                            && Convert.ToInt16((item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue) == 0)
                        {
                            varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_PaymentModeID;
                            Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            e.Canceled = true;
                        }


                        if ((item["InstrumentNumber"].Controls[0] as TextBox).Text == "" &&
                            Convert.ToInt16((item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue) != 7)
                        {
                            if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)
                                && Convert.ToInt16((item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue) != 1)
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                        if ((item["InstrumentDate"].Controls[0] as RadDatePicker).SelectedDate == null
                            && Convert.ToInt16((item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue) != 7)
                        {
                            if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)
                                && Convert.ToInt16((item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item["PaymentModeID"].Controls[0] as RadComboBox).SelectedValue) != 1)
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }

                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID] = 0;
                                //DataSet_Row[pconst_grdJournalVoucherDetailInformation_BaseAmount] = DataSet_Row["Amount"].ToString();
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Add(DataSet_Row);

                                ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJournalVoucherDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_Edit] = true;
                                //DataSet_Row[pconst_grdJournalVoucherDetailInformation_BaseAmount] = DataSet_Row["Amount"].ToString();
                                ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJournalVoucherDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_Delete].ToString()));
                    ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                }

                txtDebitBaseamount.Text = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero).ToString();//Vivek
                txtCreditbaseamount.Text = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero).ToString();//Vivek
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, false);

                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_DebitCreditID)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_DebitCreditID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_CurrencyID)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_Amount, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_ExchangeRate)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_ExchangeRate, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_PaymentModeID)
                {
                    ajxmngr.Alert("Please Select Payment Mode");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, "PaymentModeID", false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_PartyNature)
                {
                    ajxmngr.Alert("Please Select Party Nature");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_PartyNature, false);
                }

                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_InstrumentNumber)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, "InstrumentNumber", false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_InstrumentDate)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, "InstrumentDate", false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_MICRno)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_MICRno, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_BankName)
                {
                    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_BankName, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_RefDocNo)
                {
                    ajxmngr.Alert("Please Select Invoice No.");
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_SupplierInvNo)
                {
                    ajxmngr.Alert("Please Provide Ref No.");
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_SupplierInvDate)
                {
                    ajxmngr.Alert("Please Provide Ref No Date.");
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_SupplierInvNo1)
                {
                    ajxmngr.Alert("Please Provide Supplier Inv. No.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_SupplierInvNo1, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_SupplierInvDate1)
                {
                    ajxmngr.Alert("Please Provide Supplier Inv. Date ");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_SupplierInvDate1, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        #region SetDateCulture

        private void SetDateCulture()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                dtpVoucherdate.Calendar.CultureInfo = new System.Globalization.CultureInfo("en-US");
                dtpReferenceEntryDate.Calendar.CultureInfo = new System.Globalization.CultureInfo("en-US");
                dtpVoucherdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            }
            else
            {
                dtpVoucherdate.Calendar.CultureInfo = new System.Globalization.CultureInfo("ar-SA");
                dtpReferenceEntryDate.Calendar.CultureInfo = new System.Globalization.CultureInfo("ar-SA");
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.ToCultureDate(BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)));
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.ToCultureDate(BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)));

            }


        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                hdfOUCalendarStartingDate.Value = "";
            }

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            }

            else if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvVoucherno.Enabled = true;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvVoucherno.Enabled = false;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }


            //txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;

            //if ((cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))) || (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingType.SelectedValue == ""))
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    rqfvVoucherno.Enabled = true;
            //}
            //else
            //{
            //    ViewState["AutomaticNumberingSystem"] = true;
            //    rqfvVoucherno.Enabled = false;
            //}
        }

        #endregion

        protected void cmbVoucherType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();


                if (cmbVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        if (cmbVoucherType.SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers).ToString())  // "1005"
                        {
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID].Visible = false;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_IsPDC].Visible = false;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate].Visible = false;


                            //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_PaymentModeID.Remove(pconst_grdJournalVoucherDetailInformation_PaymentModeID.Length - 1);
                            //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentDate.Length - 1);
                            //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Length - 1);
                            //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName.Remove(pconst_grdJournalVoucherDetailInformation_BankName.Length - 1);
                        }
                        else
                        {
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID].Visible = true;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_IsPDC].Visible = true;
                            grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate].Visible = true;
                            grdJournalVoucherDetailInformation.Rebind();
                        }
                    }
                    SearchResult = objWS_Finance.FI_ACC_MVoucherSetting_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MVoucherSetting, objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID, 0, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        btnSave.Enabled = true;
                        hdfOnlyBankandCashAC.Value = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OnlyBankandCashAccount"]).ToString();
                        hdfRequiredBankInstrumentInfo.Value = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["RequiredBankInstrumentInfo"]).ToString();
                    }
                    else
                    {
                        hdfOnlyBankandCashAC.Value = "false";
                        hdfRequiredBankInstrumentInfo.Value = "false";
                    }

                    //if ((hdfRequiredBankInstrumentInfo.Value == "" ? false : Convert.ToBoolean(hdfRequiredBankInstrumentInfo.Value)) == true)
                    //{
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = true;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;
                    //}
                    //else
                    //{
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentDate.Length - 1);
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Length - 1);
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno.Remove(pconst_grdJournalVoucherDetailInformation_MICRno.Length - 1);
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName.Remove(pconst_grdJournalVoucherDetailInformation_BankName.Length - 1);
                    //}

                }
                else
                {
                    btnSave.Enabled = true;
                    hdfOnlyBankandCashAC.Value = "";
                    hdfRequiredBankInstrumentInfo.Value = "";
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = true;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;
                }

                if (hdfOrganizationUnitID.Value != "")
                {
                    if (cmbVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                    }

                    if (cmbNumberingType.Items.Count == 0)
                    {
                        txtNumberingType.Text = "";
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                        Set_Numbering_System_ViewState();

                    }
                    else
                    {
                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();

                    }

                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                if (grdJournalVoucherDetailInformation.MasterTableView.Items.Count > 0)
                {
                    //BL_Common.Error_Message.ShowConfirm((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack"] = true;
                }
                else
                {
                    ViewState["VoucherTypeID_Old"] = Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue);
                    ViewState["OnlyBankandCashAC_Old"] = Convert.ToBoolean(hdfOnlyBankandCashAC.Value == "" ? "false" : hdfOnlyBankandCashAC.Value);
                    ViewState["RequiredBankInstrumentInfo_Old"] = Convert.ToBoolean(hdfRequiredBankInstrumentInfo.Value == "" ? "false" : hdfRequiredBankInstrumentInfo.Value);
                    ViewState["SaveState_Old"] = Convert.ToBoolean(btnSave.Enabled);
                }
                if (ViewState["VoucherType"].ToString() != cmbVoucherType.SelectedValue)//grdJournalVoucherDetailInformation.Items.Count == 0)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocCode"] = true;
                    //ViewState["VoucherType"] = cmbVoucherType.SelectedValue;
                    return;
                }
                //ViewState["VoucherType"] = cmbVoucherType.SelectedValue;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
                Set_Numbering_System_ViewState();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (cmbNumberingType.Items.Count == 0)
                {
                    txtNumberingType.Text = "";
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    Set_Numbering_System_ViewState();

                }
                else
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();

                }

            }
        }

        protected void txtVoucherno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtVoucherno.Text.Trim(), "", Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue), 0, 0, 0);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfVoucherNo.Value = My_DataRow["ID"].ToString();
                txtVoucherno.Text = My_DataRow["TransactionNumber"].ToString();
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(txtVoucherno);
            }
        }

        protected void imgbtnVoucherNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVoucherno_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == cmbVoucherType)
            {

                if (cmbVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbVoucherType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                }

                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }

            }
            else if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }

            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }


            }

            else if (sender == txtVoucherno)
            {
                if (txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
            }

        }



        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVoucherType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Voucher_Type, false, true);

        }

        //Grid New Code

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtVoucherno, txtVoucherno.ID, imgbtnVoucherNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtVoucherno1, txtVoucherno1.ID, imgbtnVoucherNo1.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, hlnkHelp);

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    Fill_Combo();

                    cmbVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["VoucherID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["PartyID"] = 0;
                    hdfPartyID.Value = "0";
                    ViewState["GeneralLedgerAccountID"] = 0;
                    hdfGeneralLedgerAccountID.Value = "0";
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["VoucherTypeID_Old"] = 0;
                    ViewState["VoucherType"] = 0;
                    ViewState["IsCopy"] = false;

                    SetDateCulture();
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToInt16(cmbVoucherType.SelectedValue), false);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SetRelatedButtonsAttributes();
                    Page_Locking_Setup();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJournalVoucherDetailInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_Remark1].Visible = false;
                    }
                    else
                    {
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_Remark1].Visible = true;
                    }
                    lnkbtnViewErrorDetails.Visible = false;
                    //if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    //{
                    //    cmbVoucherType.SelectedValue = "1005";
                    //    ViewState["VoucherType"] = "1005";
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID].UniqueName = pconst_grdJournalVoucherDetailInformation_PaymentModeID.Remove(pconst_grdJournalVoucherDetailInformation_PaymentModeID.Length - 1);
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentDate.Length - 1);
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Length - 1);
                    //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName.Remove(pconst_grdJournalVoucherDetailInformation_BankName.Length - 1);
                    //}

                    //else
                    {

                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_PaymentModeID].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_IsPDC].Visible = true;
                        grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankDate].Visible = true;
                    }
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                    //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;

                    btnAccountEffect.Visible = false;
                    //string str = Convert.ToString(Request.QueryString["SSCID"]);
                    //string TransactionNumber = str.Substring(str.LastIndexOf('=') + 1);
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        if (Request["TransactionNumber"].ToString() == "...")
                        //if (TransactionNumber == "...")
                        {
                            hdfDocumentProcessID.Value = Request["DocumentProcessID"].ToString();
                            hdfSourceEntry.Value = "Common_TDocumentCollection";
                            cmbVoucherType.SelectedValue = Convert.ToString(Request.QueryString["SSCID"]);
                            ViewState["VoucherType"] = Convert.ToInt16(Request.QueryString["SSCID"]);
                            cmbVoucherType_SelectedIndexChanged(null, null);
                        }
                        else
                        {
                            txtVoucherno.Text = Request["TransactionNumber"].ToString();
                            // txtVoucherno.Text = TransactionNumber;
                            btnSearch_Click(sender, e);
                        }
                    }
                    else
                    {
                        ViewState["SSCID"] = Convert.ToInt16(Request.QueryString["SSCID"]);


                        ViewState["VoucherType"] = ViewState["SSCID"].ToString();
                        cmbVoucherType.SelectedValue = ViewState["SSCID"].ToString();

                        cmbVoucherType_SelectedIndexChanged(null, null);
                    }
                    Label HeaderLabel = this.FindControl("lblScreenInformation") as Label;
                    if (cmbVoucherType.SelectedValue == "1024")
                    {
                        HeaderLabel.Text = "Voucher - Receipt";
                    }
                    else if (cmbVoucherType.SelectedValue == "1020")
                    {
                        HeaderLabel.Text = "Voucher - Payment";
                    }
                    if (cmbVoucherType.SelectedValue == "1005")
                    {
                        HeaderLabel.Text = "Voucher - Journal Voucher";
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    cmbVoucherType.Enabled = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());

                }
                finally
                {
                    objWS_Finance = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        protected bool Save()
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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


                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    string varJournalVoucherNo;
                    int varJournalvoucherID;
                    int varJournalvoucherReferenceID;
                    int varError_Number = 0;

                    bool IsCopy = Convert.ToBoolean(ViewState["IsCopy"]);
                    if (IsCopy == true)
                    {
                        DataSet dbset = new DataSet();
                        dbset = (ViewState["FI_ACC_TVoucher_Detail"] as DataSet);

                        for (int i = 0; i < dbset.Tables[0].Rows.Count; i++)
                        {
                            for (int j = 0; j < dbset.Tables[0].Columns.Count; j++)
                            {
                                if (j == 2)
                                {
                                    dbset.Tables[0].Rows[i][j] = 0;
                                }
                                //dbset.Tables[0].Rows[i][2] = 0;
                            }
                        }
                        ViewState["FI_ACC_TVoucher_Detail"] = dbset;
                    }

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TVoucher_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_ACC_TVoucher_Update(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher,
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherID"],
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"],
                                txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(),
                                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtParticulars.Text, objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"], Convert.ToInt16(cmbVoucherType.SelectedValue), (ViewState["FI_ACC_TVoucher_Detail"] as DataSet),
                                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Copy()),
                                Convert.ToInt32(hdfDocumentProcessID.Value == "" ? "0" : hdfDocumentProcessID.Value), hdfSourceEntry.Value);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_ACC_TVoucher_Insert(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue), txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (ViewState["FI_ACC_TVoucher_Detail"] as DataSet), out varJournalVoucherNo, out varJournalvoucherID, out varJournalvoucherReferenceID,
                                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Copy()),
                                Convert.ToInt32(hdfDocumentProcessID.Value == "" ? "0" : hdfDocumentProcessID.Value), hdfSourceEntry.Value);

                            //$$$ If insert into database is sucessful--
                            if (varError_Number == 0)
                            {
                                ViewState["Transactionnumber"] = varJournalVoucherNo;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                Set_Operation_Button();
                                //Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varJournalVoucherNo;
                                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_Finance = null;

                    }
                }

            }
            return false;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Finance.FI_ACC_TVoucher_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        objLogin_Information.LoginUserID, 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0,
                        txtVoucherno.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "",
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Finance.FI_ACC_TVoucher_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue), txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), txtParticulars.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["FI_ACC_TVoucher_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_TVoucher_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                    //decimal vatDebit = 0;
                    //decimal varCredit = 0;
                    //decimal varTotalDebitCredit = 0;
                    //vatDebit = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                    //varCredit = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                    //varTotalDebitCredit = vatDebit - varCredit;

                    //if (varTotalDebitCredit != 0)
                    //{
                    //    ajxmngr.Alert("Please reverify entry as debit and credit amount is mismatched");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    //}

                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    if (objWS_Finance.Reverify_Debit_Credit_Amount(Convert.ToInt32(ViewState["ReferenceID"]),
                            Convert.ToInt32(ViewState["VoucherID"]),
                            Convert.ToInt32(ViewState["VoucherType"]),
                            Convert.ToString(txtVoucherno.Text.Trim())) != 0)
                    {
                        ajxmngr.Alert(BL_Common.Common.Const_Reverify_Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }


                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Finance = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string varErrorMsg = Delete_Confirm_From_DataSet((DataSet)ViewState["FI_ACC_TVoucher_Detail"]);
            if (varErrorMsg != "")
            {
                ajxmngr.Alert(varErrorMsg);
                return;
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
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TVoucher_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count;
                    int varDeletedJournalVoucherID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherID"].ToString());
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Finance.FI_ACC_TVoucher_Delete(varDeletedJournalVoucherID, varReferenceID, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), objLogin_Information.LoginUserID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["FI_ACC_TVoucher_DataSet"] = Sql_MyDataSet;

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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                }
                finally
                {
                    objWS_Finance = null;
                    Sql_MyDataSet = null;

                }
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TVoucher_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_TVoucher_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["FI_ACC_TVoucher_DataSet"] = Sql_MyDataSet;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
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
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void grdJournalVoucherDetailInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJournalVoucherDetailInformation.DataSource = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
            }
        }

        protected void grdJournalVoucherDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJournalVoucherDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJournalVoucherDetailInformation, (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail], pconst_grdJournalVoucherDetailInformation_Edit, pconst_grdJournalVoucherDetailInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }
        protected void dsPaymentModeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPaymentModeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_PaymentMode, true);
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, objLogin_Information.LoginLanguageID, true);
        }

        protected void grdJournalVoucherDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJournalVoucherDetailInformation, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item["RefDocDate"].Controls[0] as TextBox).ReadOnly = true;
                //(item["RefDocDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).MaxValue = 922337203685476.5807;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685476.5807;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if (Convert.ToByte(((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");

                if (cmbVoucherType.SelectedValue == "1024")
                {
                    if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" || (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "0")
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer).ToString();
                    }
                    OK(item, (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox));
                    //cmbPartyNature_SelectedIndexChanged((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox), new EventArgs());
                }
                else
                {
                    OK(item, (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox));
                    // cmbPartyNature_SelectedIndexChanged((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox), new EventArgs());
                }

                if (cmbVoucherType.SelectedValue == "1005")
                {
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Bank Details").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Cash Detail").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Employee").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Others").Visible = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Bank Details").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Cash Detail").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Employee").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).Items.FindItemByText("Others").Visible = true;
                }
                if (((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0")
                {
                    (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }
                if (Convert.ToByte(((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == (byte)objLogin_Information.LocalCurrencyID && cmbVoucherType.SelectedValue != "1020")
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(1);
                    (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;
                }
                if (Convert.ToByte(((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) != 0 && Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text) != 0 && cmbVoucherType.SelectedValue != "1020")
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;
                }
                //   Check_PaymentMode_DB((item[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox), item);

                ViewState["RowIndex"] = grdJournalVoucherDetailInformation.Items.Count;

                if ((item[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                       0,
                        Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text));
                   // Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                    //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh //loki
                }
                else
                {
                    if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment) ||
                        Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                    {
                    

                        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                          0,
                          Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text));
                        //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh

                        combo.Text = (item[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text;
                    }
                    else
                    {
                       
                        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                            0,
                            Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text));
                        //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh
                        combo.Text = (item[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text;
                    }
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdJournalVoucherDetailInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox));
                }


                if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                    //combo.Enabled = true;
                    if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }

                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    combo.Enabled = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Text = "";
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cash").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Bank Draft").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cheque").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Credit Card").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Discount Card").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Gift Coupons / Vouchers").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Direct Debit").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("NEFT/RTGS").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Others/DD").Visible = false;

                }
                else if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                    //combo.Enabled = true;
                    if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    combo.Enabled = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Text = "";
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cash").Visible = false;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Bank Draft").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cheque").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Credit Card").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Discount Card").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Gift Coupons / Vouchers").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Direct Debit").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("NEFT/RTGS").Visible = true;
                    (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Others/DD").Visible = true;
                }

                //Added by sudhir
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceAdjustment).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C).ToString() ||
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt).ToString() ||
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }

                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(0).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                else
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }

                if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString())
                {
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvanceAdjustment).ToString())
                    {
                        combo.Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    }
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice).ToString())
                    {
                        combo.Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    }
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice).ToString())
                    {
                        combo.Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    }
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C).ToString()
                        || (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D).ToString())
                    {
                        combo.Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    }
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment).ToString())
                    {
                        combo.Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    }
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry).ToString())
                    {
                        combo.Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    }
                }
                if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee).ToString())
                {
                    if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others).ToString())
                    {
                        combo.Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    }
                    else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "12010")
                    {
                        combo.Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    }
                    else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "7114")
                    {
                        combo.Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                        (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    }
                }
            }
            //End by sudhir        
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdJournalVoucherDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if (Convert.ToInt32(grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].Text == "" ? "0" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].Text) != 0
                    && (grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_PartyNature].Text == "" ? "" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_PartyNature].Text) != ""
                    //&& (Convert.ToDecimal(grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Text == "" ? "0" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Text) <= 0)
                    && ((e.CommandName == RadGrid.EditCommandName))
                    )
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed First Delete Records.");
                    return;
                }
            }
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
                ViewState["FI_ACC_TVoucher_Detail"] = null;
                ViewState["FI_ACC_TVoucher_Detail"] = (ViewState["FI_ACC_TVoucher_Detail_Original"] as DataSet).Copy();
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
                    if (cmbVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                        e.Canceled = true;
                    }
                    if ((grdJournalVoucherDetailInformation.EditItems.Count != 0) || (grdJournalVoucherDetailInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

            }
        }

        protected void grdJournalVoucherDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                Session["grdJournalVoucherDetailInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJournalVoucherDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Enabled = true;

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation("*", (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox), (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox), (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox));

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPartyNature_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbReceiptCategory_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Currency);


                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InvoiceNo].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_InvoiceNo].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbInvoiceNo_SelectedIndexChanged);

                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Client_Service) || objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Both))
                {
                    ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_PaymentMode);
                }
            }
        }

        protected void Check_Currency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmb = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(cmb.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = Convert.ToString(1);
                txtExchangeRate.Enabled = false;

                if (txtAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else
                {
                    if (Convert.ToBoolean(hdfRequiredBankInstrumentInfo.Value == "" ? "false" : hdfRequiredBankInstrumentInfo.Value) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);
                    }
                }
                txtBaseAmt.Text = txtAmount.Text;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), Convert.ToByte(cmb.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmb.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));//Vivek
                txtExchangeRate.Enabled = true;
                txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
                if (txtAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
            }
        }

        protected void Check_PaymentMode(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmb = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox;

            if (Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Bank_Draft) ||
                 Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Cheque) ||
                 Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Credit_Card) ||
                 Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Discount_Card) ||
                 Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Gift_Coupons_Vouchers))
            {
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;

                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox);

            }
            else
            {
                //  grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentDate.Length - 1);
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Length - 1);
                /// grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName.Remove(pconst_grdJournalVoucherDetailInformation_BankName.Length - 1);

                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);

            }


        }
        protected void Check_PaymentMode_DB(RadComboBox cmb, GridEditableItem varGridEditableItem)
        {
            if (Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Bank_Draft) ||
                Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Cheque) ||
                Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Credit_Card) ||
                Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Discount_Card) ||
                Convert.ToByte(cmb.SelectedValue) == (byte)(BL_Common.Common.Enum_Auto_FI_ACC_PaymentMode.Gift_Coupons_Vouchers))
            {

                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;

                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox);

            }
            else
            {

                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentDate.Length - 1);
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Length - 1);
                //  grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName.Remove(pconst_grdJournalVoucherDetailInformation_BankName.Length - 1);

                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                // grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);

            }
        }

        protected void DebitCredit(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (sender is RadNumericTextBox)
            {
                varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            }
            else if (sender is RadComboBox)
            {
                varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            }
            else
            {
                varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            }
            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmb = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            if (txtAmount.Text != "")
            {
                txtAmount.Text = Math.Round(Convert.ToDecimal(txtAmount.Text), 2).ToString();
                txtExchangeRate.Text = Math.Round(Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text), 4).ToString();

                txtBaseAmt.Text = Math.Round((Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)), 2).ToString();//Vivek

                if (cmb.SelectedIndex == (byte)BL_Common.Common.Enum_DebitCredit.Credit)
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * (-1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBaseAmt.Text) * (-1)).ToString();
                }
                else if (cmb.SelectedIndex == (byte)BL_Common.Common.Enum_DebitCredit.Debit)
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * (1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBaseAmt.Text) * (1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
                }
            }
            if ((sender as RadComboBox) == cmb)
            {
                if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox));
                }
            }

            if ((sender as RadNumericTextBox) == txtAmount)
            {
                if (txtAmount.Text == "" || txtAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
                }
                else
                {
                    if (txtExchangeRate.Enabled == true)
                    {
                        if (txtAmount.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);
                        }
                    }
                    else
                    {
                        if (Convert.ToBoolean(hdfRequiredBankInstrumentInfo.Value == "" ? "false" : hdfRequiredBankInstrumentInfo.Value) == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox);
                        }
                        else
                        {
                            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                            {

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox);
                            }
                        }
                    }
                }
            }
            if ((sender as RadNumericTextBox) == txtExchangeRate)
            {
                if (txtExchangeRate.Text == "" || txtExchangeRate.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);
                }
            }
        }

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            ViewState["PartyID"] = 0;
            hdfPartyID.Value = "0";
            ViewState["GeneralLedgerAccountID"] = 0;
            hdfGeneralLedgerAccountID.Value = "0";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == 0)
            {
                (sender as TextBox).Text = "";
                ajxmngr.Alert("Please Select Receipt Category .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox));
                return;
            }

            if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.Trim().ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Customer_Receivable_Account, 0,Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.Trim().ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Customer_Receivable_Account, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
            }
            else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Supplier_Payable_Account, false, 0, objLogin_Information.LocalCurrencyID, 0);
            }
            else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account, false, 54, 0);
            }
            else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account, false, 55, 0);
            }
            else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(12010))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Employee, false, 47, 1);
                }
                else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(7114))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Employee, false, 46, 1);
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Employee, false, 0, 0, 0);
                }
            }
            else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);
            }
            else if (Convert.ToBoolean(hdfOnlyBankandCashAC.Value == "" ? "false" : hdfOnlyBankandCashAC.Value) == true)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, (cmbVoucherType.SelectedValue == "1005" ? BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account : 0));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) && My_DataRow["CurrencyID"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["CurrencyID"].ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = My_DataRow["ExchangeRate"].ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;

                if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["CurrencyID"].ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = My_DataRow["ExchangeRate"].ToString();//Vivek
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                Check_Currency((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox), new EventArgs());
                //(varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;//Vivek
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                }
                else
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                }
            }
            if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;//Vivek
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            else
            {
                RadComboBox combo = (RadComboBox)varGridEditableItem.FindControl("cmbInvoiceNo");
                DataSet Ds = new DataSet();

                //if (((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0"
                //    && ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != "0" && ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer).ToString())
                //{
                //    objWS_Finance = new WS_DentaSoft.WS_Finance();
                //    Ds = objWS_Finance.Get_PP_MCustomer_detail(Session, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginCompanyID, 0);
                //    if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                //    {
                //        ViewState["PartyID"] = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                //        ViewState["PartyCode"] = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                //        ViewState["Party"] = Ds.Tables[0].Rows[0]["Customer"].ToString();
                //        combo.Text = "";
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"].ToString() == "" ? "0" : ViewState["PartyID"].ToString()), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true);
                //        cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                //    }
                //}
                //else if (((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0"
                //    && ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString())
                //{
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                //    objWS_Finance = new WS_DentaSoft.WS_Finance();
                //    Ds = objWS_Finance.Get_PP_MCustomer_detail(Session, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginCompanyID, 0);
                //    if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                //    {
                //        ViewState["PartyID"] = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                //        ViewState["PartyCode"] = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                //        ViewState["Party"] = Ds.Tables[0].Rows[0]["Customer"].ToString();
                //        combo.Text = "";
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"].ToString() == "" ? "0" : ViewState["PartyID"].ToString()), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true);
                //        cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                //    }
                //}
                if (((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0"
                                                                && ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != "0" && ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer).ToString()
                                                                && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C)
                                                                && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D)
                                                                && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry)
                                                                && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)
                                                                && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV))
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment) &&
                        Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment)
                        )
                    {
                        //old code 
                        //objWS_Finance = new WS_DentaSoft.WS_Finance();
                        //Ds = objWS_Finance.Get_PP_MCustomer_detail(Session, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginCompanyID, 0);
                        //if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                        //{
                        //    ViewState["PartyID"] = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                        //    ViewState["PartyCode"] = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                        //    ViewState["Party"] = Ds.Tables[0].Rows[0]["Customer"].ToString();
                        //    combo.Text = "";
                        //    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"]), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue));
                        //    cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                        //}
                        //else
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                        //}
                        //New Code added by sanjay on 7-3-19

                        if (My_DataRow.Table.Columns.Contains("CustomerID"))
                        {
                            hdfPartyID.Value = My_DataRow["CustomerID"].ToString();
                            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
                            combo.Text = "";
                            ViewState["PartyID"] = hdfPartyID.Value;
                            ViewState["GeneralLedgerAccountID"] =hdfGeneralLedgerAccountID.Value;
                            BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                                Convert.ToInt32(ViewState["PartyID"]), objLogin_Information.LoginReferenceID, 
                                Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue),
                                true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                               0, Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));
                            //change by rupesh 23/06/2022

                            
                            cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                        }
                        else
                        {
                            hdfPartyID.Value = "0";
                            hdfGeneralLedgerAccountID.Value = "0";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                        }

                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment) ||
                        Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                    {
                        combo.Text = "";
                        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, 
                            BL_Common.Common.Enum_ComboListType.Clt_Boundid, 
                            Convert.ToInt32(((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), objLogin_Information.LoginReferenceID, 
                            Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                          0,
                          Convert.ToInt32(((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)));
                        //change by rupesh 23/06/2022

                       
                        cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                    }
                }
                else if (((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0"
                    && ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString()
                    && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C)
                    && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D)
                    && Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry))
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment) &&
                        Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                    {
                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        Ds = objWS_Finance.Get_PP_MCustomer_detail(Session, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginCompanyID, 1,
                             Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                        if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                        {
                            ViewState["PartyID"] = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                            ViewState["PartyCode"] = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                            ViewState["Party"] = Ds.Tables[0].Rows[0]["Customer"].ToString();
                            ViewState["GeneralLedgerAccountID"] =
                                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text; //pending

                            combo.Text = "";
                            BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"]), objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                              0, Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));
                            //change by rupesh 23/06/2022

                          
                            cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                        }
                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment) ||
                        Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                    {
                        //start rupesh
                        int PartyID = Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                        //end Rupesh
                        combo.Text = "";
                        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 
                            Convert.ToInt32(((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)),
                            objLogin_Information.LoginReferenceID, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue),
                            true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                            0,
                            Convert.ToInt32(((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)));
                        //change by rupesh 23/06/2022


                        cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                    }
                    else if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvanceAdjustment))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C)
                        || Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox));
                    }
                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJournalVoucherDetailInformation_Row"];
                    txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                Set_Grid_Value_From_DataSet(0, 0, true, Convert.ToInt16(cmbVoucherType.SelectedValue), false);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = null;
                                ViewState["VoucherType"] = cmbVoucherType.SelectedValue;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                            }
                            else
                            {
                                cmbVoucherType.SelectedValue = ViewState["VoucherType"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                            }
                            ViewState["ConfirmationPostBack_RefDocCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbVoucherType.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                BL_Common.Grid_Common_Function.Clear_Grid(grdJournalVoucherDetailInformation);
                                if ((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Count > 0)
                                {
                                    (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_tjournalvoucherdetail].Rows.Clear();
                                    grdJournalVoucherDetailInformation.Rebind();
                                    Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = null;
                                }
                                ViewState["ConfirmationPostBack"] = false;

                                ViewState["VoucherTypeID_Old"] = Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue);
                                ViewState["OnlyBankandCashAC_Old"] = Convert.ToBoolean(hdfOnlyBankandCashAC.Value == "" ? "false" : hdfOnlyBankandCashAC.Value);
                                ViewState["RequiredBankInstrumentInfo_Old"] = Convert.ToBoolean(hdfRequiredBankInstrumentInfo.Value == "" ? "false" : hdfRequiredBankInstrumentInfo.Value);
                                ViewState["SaveState_Old"] = Convert.ToBoolean(btnSave.Enabled);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            else
                            {
                                cmbVoucherType.SelectedValue = ViewState["VoucherTypeID_Old"].ToString();
                                hdfOnlyBankandCashAC.Value = ViewState["OnlyBankandCashAC_Old"].ToString();
                                hdfRequiredBankInstrumentInfo.Value = ViewState["RequiredBankInstrumentInfo_Old"].ToString();
                                btnSave.Enabled = Convert.ToBoolean(ViewState["SaveState_Old"].ToString());
                                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                txtNumberingType.Text = "";

                                if (hdfOrganizationUnitID.Value != "")
                                {
                                    if (cmbVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);

                                    if (cmbNumberingType.Items.Count == 0)
                                    {
                                        txtNumberingType.Text = "";
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    else
                                    {
                                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                    }
                                    Set_Numbering_System_ViewState();
                                }
                                else
                                {
                                    cmbNumberingType.Items.Clear();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }

                            }

                            if (cmbVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                //if ((hdfRequiredBankInstrumentInfo.Value == "" ? false : Convert.ToBoolean(hdfRequiredBankInstrumentInfo.Value)) == true)
                                //{
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = true;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;
                                //}
                                //else
                                //{
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = false;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = false;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = false;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = false;
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentDate.Length - 1);
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Remove(pconst_grdJournalVoucherDetailInformation_InstrumentNumber.Length - 1);
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno.Remove(pconst_grdJournalVoucherDetailInformation_MICRno.Length - 1);
                                //    grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName.Remove(pconst_grdJournalVoucherDetailInformation_BankName.Length - 1);
                                //}
                            }
                            else
                            {
                                btnSave.Enabled = true;
                                hdfOnlyBankandCashAC.Value = "false";
                                hdfRequiredBankInstrumentInfo.Value = "false";
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].Visible = true;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].Visible = true;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].Visible = true;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].Visible = true;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentDate].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentDate;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_InstrumentNumber].UniqueName = pconst_grdJournalVoucherDetailInformation_InstrumentNumber;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_MICRno].UniqueName = pconst_grdJournalVoucherDetailInformation_MICRno;
                                //grdJournalVoucherDetailInformation.Columns[pconst_grdJournalVoucherDetailInformation_ColIndex_BankName].UniqueName = pconst_grdJournalVoucherDetailInformation_BankName;
                            }
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtVoucherno.Text = ViewState["Transactionnumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];

                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];

                            }
                            ViewState["Transactionnumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher);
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
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtVoucherno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfVoucherNo);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtVoucherno);
                                                varControlArrayList.Add(dtpVoucherdate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                if (txtVoucherno.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtVoucherno);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtVoucherno1.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfVoucherNo1);
                                                varControlArrayList.Add(hdfReferenceID);
                                                varControlArrayList.Add(txtVoucherno1);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                if (txtVoucherno1.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno1);
                                                }
                                            }
                                        }
                                        break;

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
                                                    if (cmbVoucherType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                        if (cmbNumberingType.Items.Count > 0)
                                                        {
                                                            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();

                                                        }
                                                        else
                                                        {
                                                            txtNumberingType.Text = "";
                                                            Set_Numbering_System_ViewState();
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                        }

                                                    }
                                                    else
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingType.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingType.Text = "";
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdJournalVoucherDetailInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJournalVoucherDetailInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode)
                                                    {

                                                        if (Convert.ToInt16(varSearchComponent[1]) != (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch_New)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                        }
                                                        else
                                                        {
                                                            varControlArrayList.Add(hdfPartyID);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add(null);
                                                            varControlArrayList.Add(null);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                            ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = hdfGeneralLedgerAccountID.Value;
                                                        }

                                                        if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;
                                                                }
                                                                else
                                                                {
                                                                    Check_Currency(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox), new EventArgs());
                                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;
                                                                }
                                                                else
                                                                {
                                                                    Check_Currency(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox), new EventArgs());
                                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                                                                }
                                                            }

                                                            RadComboBox combo = (RadComboBox)(e1.Item as GridEditableItem).FindControl("cmbInvoiceNo");
                                                            DataSet Ds = new DataSet();

                                                            if ((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0"
                                                                && (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) != "0" && (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer).ToString()
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV))
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment)
                                                                    && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment)
                                                                    )
                                                                {
                                                                    //objWS_Finance = new WS_DentaSoft.WS_Finance();
                                                                    //Ds = objWS_Finance.Get_PP_MCustomer_detail(Session, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginCompanyID, 0);
                                                                    //if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                                                                    //{
                                                                    //    ViewState["PartyID"] = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                                                                    //    ViewState["PartyCode"] = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                                                                    //    ViewState["Party"] = Ds.Tables[0].Rows[0]["Customer"].ToString();
                                                                    //    combo.Text = "";
                                                                    //    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"]), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue));
                                                                    //    cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                                                    //}


                                                                    ViewState["PartyID"] = hdfPartyID.Value;
                                                                    ViewState["GeneralLedgerAccountID"] = hdfGeneralLedgerAccountID.Value;

                                                                    combo.Text = "";
                                                                    
                                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 
                                                                        Convert.ToInt32(ViewState["PartyID"]), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                                                                       0, Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));
                                                                    //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh
                                                                    cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);

                                                                }
                                                                else if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment) ||
                                                                        Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                                                                {
                                                                    combo.Text = "";
                                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                                                                        0, Convert.ToInt32((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)));
                                                                    //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh

                                                                    cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                                                }
                                                            }
                                                            else if ((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0"
                                                                && (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString()
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance)
                                                                && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry))
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment)
                                                                    && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment_S))
                                                                {
                                                                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                                                                    Ds = objWS_Finance.Get_PP_MCustomer_detail(Session, 
                                                                        Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), 
                                                                        objLogin_Information.LoginCompanyID, 1,
                                                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                                                                    if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                                                                    {
                                                                        ViewState["PartyID"] = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                                                                        ViewState["PartyCode"] = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                                                                        ViewState["Party"] = Ds.Tables[0].Rows[0]["Customer"].ToString();
                                                                        ViewState["GeneralLedgerAccountID"] =
                                                                       Convert.ToString(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                                                                        //Pending

                                                                        combo.Text = "";
                                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"]), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                                                                            0,Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));
                                                                        //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh


                                                                        cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                                                    }
                                                                }
                                                                else if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment)
                                                                    || Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment_S))
                                                                {
                                                                    combo.Text = "";
                                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 
                                                                        Convert.ToInt32((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : 
                                                                        ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)), objLogin_Information.LoginReferenceID, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                                                                        0, Convert.ToInt32((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                                                                        ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text)));
                                                                    //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh



                                                                    cmbInvoiceNo_SelectedIndexChanged(combo, new EventArgs());
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, combo);
                                                                }
                                                                else if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvanceAdjustment))
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C)
                                                                    || Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D)
                                                                    || Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C)
                                                                    || Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D))
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox));
                                                                }
                                                            }
                                                        }
                                                        Session["grdJournalVoucherDetailInformation_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));


                                                    }

                                                    Session["grdJournalVoucherDetailInformation_Row"] = null;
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
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void lnkbtnVoucher_Click(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varCustAdvNo;
            varCustAdvNo = (sender as LinkButton).Text;
            if (varCustAdvNo != "")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TInvoiceReceiptBulk();", true);
            }
        }
        private void SetRelatedButtonsAttributes()
        {
            lnkbtnCustomerAdvance.Attributes.Add("OnClick", "Open_Customer_Advance()");
            lnkbtnCustomerDebitCreditNote.Attributes.Add("OnClick", "Open_Customer_DebitCredit_Note()");
            lnkbtnCustomerAdjustmentVoucher.Attributes.Add("OnClick", "Open_Customer_AdjustmentVoucher()");
            ActivateDeactivateRelatedButtons();
        }
        private void ActivateDeactivateRelatedButtons()
        {
            string varUrl_Advance = "";
            short varSoftwareSubComponentID_Advance = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Advance, ref varUrl_Advance);

            if (varUrl_Advance != "")
            {
                lnkbtnCustomerAdvance.Enabled = true;
            }
            else
            {
                lnkbtnCustomerAdvance.Enabled = false;
                lnkbtnCustomerAdvance.Attributes.Remove("OnClick");
            }

            string varUrl_Note = "";
            short varSoftwareSubComponentID_Note = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Note, ref varUrl_Note);

            if (varUrl_Note != "")
            {
                lnkbtnCustomerDebitCreditNote.Enabled = true;
            }
            else
            {
                lnkbtnCustomerDebitCreditNote.Enabled = false;
                lnkbtnCustomerDebitCreditNote.Attributes.Remove("OnClick");
            }

            string varUrl_Voucher = "";
            short varSoftwareSubComponentID_Voucher = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Voucher, ref varUrl_Voucher);

            if (varUrl_Voucher != "")
            {
                lnkbtnCustomerAdjustmentVoucher.Enabled = true;
            }
            else
            {
                lnkbtnCustomerAdjustmentVoucher.Enabled = false;
                lnkbtnCustomerAdjustmentVoucher.Attributes.Remove("OnClick");
            }
        }
        protected void dsPartyNatureID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPartyNatureID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.JV_CustomerReceipt, false, true);
        }
        protected void dsReceiptCategory_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.LoginLanguageID, true);
        }

        protected void cmbInvoiceNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text = ViewState["PartyID"].ToString();
            if ((sender as RadComboBox).SelectedValue == "" && 
                ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                ajxmngr.Alert("Please Provide Valid Invoice No.");
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem["RefDocDate1"].Controls[0] as RadDatePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = "";

                (sender as RadComboBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                return;
            }
            if ((sender as RadComboBox).SelectedValue != "0")
            {
                string[] arr = (sender as RadComboBox).Text.Split('/');
                (sender as RadComboBox).Text = arr[0].Trim();  //Changes by rupesh
                WS_DentaSoft.WS_Account objWS_Account;
                objWS_Account = new WS_DentaSoft.WS_Account();
                if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment)
                    || Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment)
                    || Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment))
                {
                    returnVal = objWS_Account.RM_ACC_TInvoiceReceipt_Invoice_bulk(Convert.ToInt32((sender as RadComboBox).SelectedValue), (sender as RadComboBox).Text, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                }
                else
                {
                    returnVal = objWS_Account.RM_ACC_TInvoiceReceipt_Invoice_bulk(Convert.ToInt32((sender as RadComboBox).SelectedValue), (sender as RadComboBox).Text, Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                }
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocID"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocNo"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocBalanceAmount"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocAmount"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text;
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocBalanceAmount"].ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ExchangeRate"].ToString();//Vivek
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;//Vivek


                    (varGridEditableItem["RefDocDate1"].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocDate"]);

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SupplierInvNo"].ToString() != "")
                    {
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SupplierInvNo"].ToString();
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SupplierInvDate"].ToString());
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Enabled = false;
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).Enabled = false;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.NullDate;
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Enabled = true;
                        (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).Enabled = true;
                    }

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVAdjustment) ||
                        Convert.ToInt32((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment))
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocAmount_New"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RefDocAmount_New"].ToString()) > 0)
                        {
                            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }

                    if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox));
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem["RefDocDate1"].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text;
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = "";
                    (sender as RadComboBox).SelectedValue = "0";
                    if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text == "")
                    {
                        ajxmngr.Alert("Provide Invoice No. is already Used.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginReferenceID.ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem["RefDocDate1"].Controls[0] as RadDatePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text;
                //(varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = "";//Vivek
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;//Vivek
                ViewState["RefDocAmount"] = "";

                if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                }
            }
            DebitCredit((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox), new EventArgs());
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox));
        }

        protected void OK(GridEditableItem item, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
            //combo.SelectedIndex = 0;
            //combo.SelectedItem = 0;
            //combo.SelectedValue = "";
            combo.Items.Clear();
            combo.Text = "";

            if (Convert.ToInt16((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == 0)
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Text = "";
            }

            (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Enabled = false;
            (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).Enabled = false;

            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance Adjustment").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Direct Invoice").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Adjustment").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Book Credit").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Book Debit").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Order Invoice").Visible = false;

            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Adjustment").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Direct Invoice").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Invoice").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Adjustment").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Book Credit").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Book Debit").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Direct Sale").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Advance Receipt").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Receipt - JV").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = false;

            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment - S").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry - S").Visible = false;

            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Loan").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance").Visible = false;

            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Opening Balance Document").Visible = false;
            (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Advance Payment").Visible = false;

            if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdJournalVoucherDetailInformation.ID);
                combo.Enabled = false;
                combo.Text = "";
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdJournalVoucherDetailInformation.ID);
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Loan").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance").Visible = true;

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
            }
            if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Loan").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance").Visible = false;

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                //(item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = 0.ToString();
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdJournalVoucherDetailInformation.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdJournalVoucherDetailInformation.ID);

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;

                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Direct Invoice").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Invoice").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Direct Sale").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Loan").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Opening Balance Document").Visible = false;


                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Book Credit").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Book Debit").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Opening Balance Document").Visible = true;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Book Credit").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Book Debit").Visible = false;
                }

                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(1024))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Adjustment").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Advance Receipt").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Receipt - JV").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Opening Balance Document").Visible = true;
                }
                else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(1005))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Advance Receipt").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Receipt - JV").Visible = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Adjustment").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Advance Receipt").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance Receipt - JV").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Direct Invoice").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Invoice").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Direct Sale").Visible = false;
                }

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                //(item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(1);
                //(item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;//Vivek
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdJournalVoucherDetailInformation.ID);
                //combo.Enabled = false;
                combo.Text = "";

                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance Adjustment").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Direct Invoice").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Order Invoice").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Direct Invoice").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Order Invoice").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;
                }
                //(item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others).ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Book Credit").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Book Debit").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Other").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = false;

                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Book Credit").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Book Debit").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance Adjustment").Visible = false;
                }
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Loan").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Advance").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                (item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();

                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(1);
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).Enabled = true;
                //(item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
            }

            if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry - S").Visible = true;
                if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry - S").Visible = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer JV Adjustment").Visible = false;
                }
            }
            else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
            {

                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment - S").Visible = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = false;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = true;
                if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Adjustment").Visible = true;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier JV Adjustment").Visible = false;
                }

                if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment - S").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry").Visible = true;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Customer Advance Payment").Visible = true;
                }
            }
            else
            {
                if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = true;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Entry").Visible = false;
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Cheque Bounce Adjustment").Visible = false;
                }
            }

            if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020
                && Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = true;
            }
            else
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Items.FindItemByText("Supplier Advance").Visible = false;
            }

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else if ((sender as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer).ToString())
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox));
            }
            else if ((sender as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString())
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }

            if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == 0 && (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdJournalVoucherDetailInformation.ID);
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                combo.Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = "0";
                (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
            }
            else if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                && Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt).ToString()
                    || (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV).ToString())
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                    combo.Enabled = true;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        //if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                        //{
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        //}
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        //if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                        //{
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        //}
                    }
                    else
                    {
                        if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceAdjustment))
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                        else
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                        }
                    }
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt).ToString()
                    || (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV).ToString())
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                    combo.Enabled = true;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }

            }
            else if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)
                && Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                combo.Enabled = true;
                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                {
                    if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                }
                else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                {
                    if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = "0";
                }
                //----------------- Milind 19-01-2023----------------------
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";

                //----------------- Milind 19-01-2023----------------------
            }
            else if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
                && Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt).ToString()
                    || (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV).ToString())
                {
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = true;
                    //combo.Enabled = true;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = "0";
                    }
                }
                //----------------- Milind 19-01-2023----------------------
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";

                //----------------- Milind 19-01-2023----------------------
            }
            else if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail)
                && Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                //combo.Enabled = true;
                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                {
                    //if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    //{
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    //}
                }
                else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                {
                    //if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    //{
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    //}
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = "0";
                }

                //----------------- Milind 19-01-2023----------------------
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;                
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();


                //----------------- Milind 19-01-2023----------------------

                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                combo.Enabled = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Text = "";
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cash").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Bank Draft").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cheque").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Credit Card").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Discount Card").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Gift Coupons / Vouchers").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Direct Debit").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("NEFT/RTGS").Visible = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Others/DD").Visible = false;
            }
            else if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)
                && Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Text = "";

                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).Enabled = false;
                //combo.Enabled = true;
                if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                {
                    //if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    //{
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    //}
                }
                else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                {
                    //if ((item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue == "0")
                    //{
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    //}
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = "0";
                }
                //----------------- Milind 19-01-2023----------------------
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";                
                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();


                //----------------- Milind 19-01-2023----------------------
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                combo.Enabled = false;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Text = "";
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cash").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Bank Draft").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Cheque").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Credit Card").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Discount Card").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Gift Coupons / Vouchers").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Direct Debit").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("NEFT/RTGS").Visible = true;
                (item["PaymentModeID"].Controls[0] as RadComboBox).Items.FindItemByText("Others/DD").Visible = true;
            }
            else if (Convert.ToInt32((sender as RadComboBox).SelectedValue == "" ? "0" : (sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others)
                || Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue;
                (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;

                //----------------- Milind 19-01-2023----------------------
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = "0";
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                //(item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_BaseAmount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate1].Controls[0] as RadDatePicker).SelectedDate = null;
                (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo1].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = 0.ToString();  //
                (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = "0";
                
                //----------------- Milind 19-01-2023----------------------


            }
            if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)
            || Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail))
            {
                (item[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].Controls[0] as RadDatePicker).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_BankName].Controls[0] as TextBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_IsPDC].Controls[0] as CheckBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as RadDatePicker).Enabled = false;
            }
            else
            {
                (item[pconst_grdJournalVoucherDetailInformation_PaymentModeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_InstrumentNumber].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_InstrumentDate].Controls[0] as RadDatePicker).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_BankName].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_IsPDC].Controls[0] as CheckBox).Enabled = false;
                (item[pconst_grdJournalVoucherDetailInformation_BankDate].Controls[0] as RadDatePicker).Enabled = false;
            }

            if (Convert.ToInt32((sender as RadComboBox).SelectedValue) == 0 && (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text == "")
            {
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                //(item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text = "0";
                ViewState["PartyID"] = 0;
                ViewState["PartyCode"] = "";
                ViewState["Party"] = "";
                ViewState["GeneralLedgerAccountID"] = 0;
                //(item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue = 0.ToString();            
                combo.Text = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                    0,0);
                //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh

            }
        }

        protected void cmbPartyNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            OK(item, sender);
            (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "0";
            (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));

        }
        protected void cmbReceiptCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");
            if (Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Party Nature.");
                (sender as RadComboBox).SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox));
                return;
            }
            if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer).ToString())
            {
                //if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue != Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceAdjustment).ToString())
                //{
                //    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                //    (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                //}
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceAdjustment).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C).ToString() ||
                    (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;

                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1005)
                    {
                        if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_C).ToString())
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                        else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerJVBook_D).ToString())
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }

                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt).ToString()
                    || (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.CustomerAdvanceReceipt_JV).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;

                        // ----------------------- 20-01-2023 Milind Bane -------------------- //
                        //(item[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = 0.ToString();
                        //(item[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text = "";
                        // ----------------------- 20-01-2023 Milind Bane -------------------- //

                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }

                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }

                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }
                else
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                }
            }
            if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier).ToString())
            {
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierAdvanceAdjustment).ToString())
                {
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }

                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }

                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C).ToString()
                    || (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D).ToString())
                {
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_C).ToString())
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                        else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVBook_D).ToString())
                        {
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                            (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                        }
                    }
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SupplierJVAdjustment).ToString())
                {
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                }
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceEntry_S).ToString())
                {
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.ChequeBounceAdjustment_S).ToString())
                {
                    combo.Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = null;
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                }
            }
            if ((item[pconst_grdJournalVoucherDetailInformation_PartyNature].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee).ToString())
            {
                if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others).ToString())
                {
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "12010")
                {
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
                else if ((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "7114")
                {
                    if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1024)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else if (Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == 1020)
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit).ToString();
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).Enabled = true;
                    }
                    combo.Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdJournalVoucherDetailInformation_SupplierInvDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now;
                }
            }
            (item[pconst_grdJournalVoucherDetailInformation_PartyID].Controls[0] as RadNumericTextBox).Text = "0";
            BL_Common.Form_Common_Method.Combo_Fill(Session, combo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(ViewState["PartyID"]),
                objLogin_Information.LoginReferenceID, Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_ReceiptCategory].Controls[0] as RadComboBox).SelectedValue), true, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue),
                0, Convert.ToInt32(ViewState["GeneralLedgerAccountID"]));
            //24/06/2022  0 to hdfOrganizationUnitID pass by rupesh
           


            combo.Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_RefDocID].Controls[0] as RadNumericTextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_RefDocNo].Controls[0] as TextBox).Text = "";
            (item["RefDocDate1"].Controls[0] as RadDatePicker).SelectedDate = null;
            (item[pconst_grdJournalVoucherDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).Text = "";
            ViewState["RefDocAmount"] = "";
            (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_Remark1].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_Createdby].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_CreationDate].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_ModifyBy].Controls[0] as TextBox).Text = "";
            (item[pconst_grdJournalVoucherDetailInformation_ModificationDate].Controls[0] as TextBox).Text = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
        }

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAccountID, varCustomerDebitCreditNoteWOInvDetailID;
            byte varCurrencyID;
            decimal varAmount, varExchangeRate;

            varAccountID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text));
            varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_JournalVoucherDetailID].Controls[0] as RadNumericTextBox).Text);
            varCurrencyID = Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue);
            varExchangeRate = Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text));

            if (varAccountID == 0)
            {
                ajxmngr.Alert("Please Provide Account Code .");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                return;
            }
            else if (varCurrencyID == 0)
            {
                ajxmngr.Alert("Please Select Currency.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                return;
            }
            else if (varExchangeRate == 0)
            {
                ajxmngr.Alert("Please Provide Exchange Rate .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as TextBox));
                return;
            }
            else if (varAmount == 0)
            {
                ajxmngr.Alert("Please Provide Amount .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) + "," + Convert.ToInt32(ViewState["VoucherID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varCustomerDebitCreditNoteWOInvDetailID + ",'" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + 0 + ",false)", true);
        }
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information(Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), txtVoucherno.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 2)).ToString();

                if (table1.Rows.Count != 0)
                {
                    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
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

        protected string Delete_Confirm_From_DataSet(DataSet Sql_MyDataSet)
        {
            string varReturnVal = string.Empty;
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {

                    if (Sql_MyDataSet.Tables[0].Rows[i]["PartyNature"].ToString() == "12098")
                    {
                        varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session,
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherID"].ToString()),
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "",
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), 
                            Convert.ToInt32(cmbVoucherType.SelectedValue), 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                    }
                    else if (Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "12210")
                    {
                        varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherID"].ToString()),
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()),
                            Convert.ToInt32(cmbVoucherType.SelectedValue), 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                    }
                    else
                    {
                        varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherID"].ToString()),
                           Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 1, "", 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), 
                            Convert.ToInt32(cmbVoucherType.SelectedValue), 
                            Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                    }
                    if (varReturnVal != "")  //if else condition add by rupesh 21062022
                    {
                        return varReturnVal;
                    }
                }

            }
            catch (Exception ex)
            {
                varReturnVal = "";
                ajxmngr.Alert(ex.Message);
                //
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
            return varReturnVal;
        }


        protected string Delete_Confirm_From_DataSet_Grid(DataSet Sql_MyDataSet)
        {
            string varReturnVal = string.Empty;
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == true )
                    {
                        if (Sql_MyDataSet.Tables[0].Rows[i]["PartyNature"].ToString() == "12098")
                        {
                            varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                        }
                        else if (Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "12210")
                        {
                            varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                        }
                        else
                        {
                            varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 1, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()));
                        }
                        if (varReturnVal != "")  //if else condition add by rupesh 21062022
                        {
                            return varReturnVal;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                varReturnVal = "";
                ajxmngr.Alert(ex.Message);
                //
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
            return varReturnVal;
        }


        protected void btnCopyFrom_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["IsCopy"] = true;

                if (txtVoucherno1.Text == "")
                {
                    ajxmngr.Alert("Please Provide Reference Voucher no");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno1);
                    return;
                }
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), false, Convert.ToInt16(cmbVoucherType.SelectedValue), true);
                Search_CostCenter_From_Reference();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
            }
        }
        protected void imgbtnVoucherNo1_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVoucherno1_TextChanged(sender, e);
        }

        protected void txtVoucherno1_TextChanged(object sender, EventArgs e)
        {

            if (cmbVoucherType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Voucher type");
                txtVoucherno1.Text = "";
                hdfVoucherNo1.Value = "";
                hdfReferenceID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtVoucherno1.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno1.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtVoucherno1.Text.Trim(), "", Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue), 0, 0, 0);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfVoucherNo1.Value = My_DataRow["ID"].ToString();
                txtVoucherno1.Text = My_DataRow["TransactionNumber"].ToString();
                hdfReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
            }
            else
            {
                hdfVoucherNo1.Value = "";
                txtVoucherno1.Text = "";
                hdfReferenceID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno1);
            }

        }



        public void Search_CostCenter_From_Reference()
        {
            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_CC = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {

                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] == null)
                {
                    SQL_MyDataSet_Detail_Information_CC = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID_Old"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID_Old"].ToString()), true);
                    SQL_MyDataSet_Detail_Information_CC.Tables[0].TableName = i.ToString(); //ViewState["RowIndex"].ToString();
                    Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = SQL_MyDataSet_Detail_Information_CC;
                }
                else if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables.Contains(i.ToString()) == false)
                {
                    SQL_MyDataSet_Detail_Information_CC = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue), Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID_Old"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID_Old"].ToString()), true);
                    SQL_MyDataSet_Detail_Information_CC.Tables[0].TableName = i.ToString();//ViewState["RowIndex"].ToString();
                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information_CC.Tables[i.ToString()].Copy());
                }
            }
        }




        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_fi_acc_TVoucher.rpt"));
                if (objWS_Report.Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["VoucherID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                    Convert.ToInt32(ViewState["VoucherType"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["VoucherType"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    return;
                }
            }
            else
            {
                ajxmngr.Alert("No record found !!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
        }


        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Check for Lock setup

            if (dtpVoucherdate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher), Convert.ToInt32(objLogin_Information.LoginUserID), dtpVoucherdate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                //btnSave_Top.Enabled = false;
                dtpVoucherdate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    //btnSave_Top.Enabled = Convert.ToBoolean((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
            }
            //
        }

        protected void dtpVoucherdate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Page_Locking_Setup();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
        }


        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];

            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information_CC = new DataSet();
            
            bool varIsExist = false;

            DataSet ds_result = new DataSet();

            if (grdJournalVoucherDetailInformation.Items.Count > 0 && Convert.ToInt32(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue) == Convert.ToInt32(1024))
            {
                if (SQL_MyDataSet_Detail_Information.Tables[0].Select("PartyNature in (12098) and Delete = false ").Count() == 0)
                {
                    ajxmngr.Alert("Atleast one Bank Detail is required for Customer Receipt.. !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return;
                }
                if (grdJournalVoucherDetailInformation.Items.Count > 0 && grdJournalVoucherDetailInformation.MasterTableView.IsItemInserted == true)
                {
                    ajxmngr.Alert("Cannot be upload file in screen edit mode");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return;
                }
                if (fuBtnUpload.HasFile == true)
                {
                    string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                    if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                    {
                        string strFileName = fuBtnUpload.FileName;
                        string strFileType = varFileExt;
                        string strNewPath = string.Empty;

                        if (varFileExt.ToLower() == ".xls")
                        {
                            if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "CustomerReceipt")
                            {
                                ajxmngr.Alert("File name is not same as dowloaded file name.");
                                return;
                            }
                        }

                        if (varFileExt.ToLower() == ".xlsx")
                        {
                            if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "CustomerReceipt")
                            {
                                ajxmngr.Alert("File name is not same as dowloaded file name.");
                                return;
                            }
                        }

                        if (varFileExt.ToLower() == ".xls")
                        {
                            strFileType = ".xls";//".xlsx";
                            strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        else if (varFileExt.ToLower() == ".xlsx")
                        {
                            strFileType = ".xlsx";//".xlsx";
                            strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        else
                        {
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        ViewState["strFileType"] = strFileType;
                        ViewState["strNewPath"] = strNewPath;

                        ds_result = objWS_Finance.JV_Import
                                    (ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(),
                                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                        if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                        {
                            if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                            {

                                SQL_MyDataSet_Detail_Information.Tables[0].Merge(ds_result.Tables[0]);
                                SQL_MyDataSet_Detail_Information.AcceptChanges();
                                txtDebitBaseamount.Text = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero).ToString();//Vivek
                                txtCreditbaseamount.Text = Math.Round((BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_BaseAmount, pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero).ToString();//Vivek
                                ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information;

                                grdJournalVoucherDetailInformation.DataSource = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                                grdJournalVoucherDetailInformation.DataBind();
                                ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                                lnkbtnViewErrorDetails.Visible = false;
                                ViewState["OrganizationMapping_Edit_Row"] = true;

                                //added by Namrata to include cost center details on excel import
                                if(ds_result != null || ds_result.Tables[2].Rows.Count > 0)
                                {
                                    for (int i = 0; i < ds_result.Tables[2].Rows.Count; i++)
                                    {
                                        if (ds_result.Tables[2].Rows[i]["CostCenterID"].ToString() != "0")
                                        {
                                            DataTable SQl_MyDataTable_CC = new DataTable();
                                            SQl_MyDataTable_CC.Columns.Add("Edit", typeof(bool));
                                            SQl_MyDataTable_CC.Columns.Add("Delete", typeof(bool));
                                            SQl_MyDataTable_CC.Columns.Add("CostCenterDetailID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("RefDocReferenceID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("RefDocSoftwareSubComponentID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("RefDocID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("RefDocDetailID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("CostCenterID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("CostCenterCode", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("CostCenter", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("CreditDebitID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("CreditDebit", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("EmployeeID", typeof(int));
                                            SQl_MyDataTable_CC.Columns.Add("EmployeeCode", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("Employee", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("Amount", typeof(decimal));
                                            SQl_MyDataTable_CC.Columns.Add("Remark", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("Remark1", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("Createdby", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("CreationDate", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("ModifyBy", typeof(string));
                                            SQl_MyDataTable_CC.Columns.Add("ModificationDate", typeof(string));

                                            int row = i + 1;
                                            DataRow[] dr = ds_result.Tables[2].Select("RowNum = " + row + "");
                                            foreach (DataRow r in dr)
                                            {
                                                SQl_MyDataTable_CC.Clear();
                                                SQl_MyDataTable_CC.ImportRow(r);
                                            }
                                            SQL_MyDataSet_Detail_Information_CC.Tables.Add(SQl_MyDataTable_CC);
                                            SQL_MyDataSet_Detail_Information_CC.AcceptChanges();

                                            int tableno = SQL_MyDataSet_Detail_Information_CC.Tables.Count > 0 ? SQL_MyDataSet_Detail_Information_CC.Tables.Count - 1 : 0;

                                            SQL_MyDataSet_Detail_Information_CC.Tables[tableno].TableName = row.ToString();                                         

                                            if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] == null)
                                            {
                                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] = SQL_MyDataSet_Detail_Information_CC;
                                            }
                                            else if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables.Contains(row.ToString()) == false)
                                            {
                                                (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information_CC.Tables[row.ToString()].Copy());
                                            }
                                        }
                                    }
                                }
                                //added by Namrata to include cost center details
                            }
                            else
                            {
                                ds_result.Tables[0].Rows.Clear();
                                ViewState["FI_ACC_TVoucher_Detail_Import_DataSet"] = ds_result;
                                ViewState["Detail_Original"] = ds_result.Copy();
                                grdJournalVoucherDetailInformation.DataSource = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                                grdJournalVoucherDetailInformation.DataBind();
                                ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert("Incorrect data found in file.");
                            }
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["FI_ACC_TVoucher_Detail_Import_DataSet"] = ds_result;
                            ViewState["Detail_Original"] = ds_result.Copy();
                            grdJournalVoucherDetailInformation.DataSource = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                            grdJournalVoucherDetailInformation.DataBind();

                            if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                            {
                                ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert("Incorrect data found in file.");
                            }
                            else
                            {
                                ds_result.Tables[1].Rows.Clear();
                                ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                                lnkbtnViewErrorDetails.Visible = false;
                                ajxmngr.Alert("No Records Found.");
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("File type should be .xls or .xslx");
                    }
                }

                else
                {
                    ajxmngr.Alert("File not found");
                }
                objWS_Finance.Dispose();
            }
            else
            {
                ajxmngr.Alert("Atleast one Bank Detail is required for Customer Receipt.. !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                return;
            }
        }
    }
}



