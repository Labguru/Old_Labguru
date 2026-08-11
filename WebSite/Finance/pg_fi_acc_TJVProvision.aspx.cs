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
using System.Globalization;

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_TJVProvision : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TVoucher = 0;
        const byte pconstDataSet_Table_FI_aa_tjournalvoucherdetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdJournalVoucherDetailInformation_Edit = "Edit";
        const string pconst_grdJournalVoucherDetailInformation_Delete = "Delete";
        const string pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID = "JVProvisionDetailID";
        const string pconst_grdJournalVoucherDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJournalVoucherDetailInformation_JVProvisionID = "JVProvisionID";

        const string pconst_grdJournalVoucherDetailInformation_AccrualID = "AccrualID#";

        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdJournalVoucherDetailInformation_SupplierInvNo = "ReferenceNo";
        const string pconst_grdJournalVoucherDetailInformation_DebitCreditID = "DebitCreditID#";
        const string pconst_grdJournalVoucherDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdJournalVoucherDetailInformation_Currency = "Currency";
        const string pconst_grdJournalVoucherDetailInformation_Amount = "Amount#";
        const string pconst_grdJournalVoucherDetailInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdJournalVoucherDetailInformation_CostCenter = "CostCenter";
        const string pconst_grdJournalVoucherDetailInformation_Remark = "Remark";
        const string pconst_grdJournalVoucherDetailInformation_Createdby = "Createdby";
        const string pconst_grdJournalVoucherDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdJournalVoucherDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJournalVoucherDetailInformation_ModificationDate = "ModificationDate";
        const string pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency = "AllowOtherCurrency";

        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_JVProvisionDetailID = 2;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_JVProvisionID = 4;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_AccrualID = 5;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountID = 6;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountCode = 7;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccount = 8;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_SupplierInvNo = 9;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_DebitCreditID = 10;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CurrencyID = 11;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Currency = 12;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Amount = 13;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ExchangeRate = 14;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CostCenter = 15;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Remark = 16;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_Createdby = 17;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_CreationDate = 18;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdJournalVoucherDetailInformation_ColIndex_ModificationDate = 20;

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
                ViewState["JVProvisionID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JVProvisionID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["VoucherType"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["VoucherTypeSoftwareSubComponentID"].ToString();
                //cmbVoucherType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["VoucherTypeSoftwareSubComponentID"].ToString();
                //cmbVoucherType.Enabled = false;

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();
                btnAccountEffect.Visible = true;
                //btnExport.Visible = true;
                // btnExprtToExcel.Visible = true;
                txtNumberingType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                txtVoucherno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherNo"].ToString();
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"].ToString());
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"]).ToString();

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"].ToString());
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, 0, false);
                txtDebitBaseamount.Text = Math.Round(Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false), 2, MidpointRounding.AwayFromZero).ToString();
                txtCreditbaseamount.Text = Math.Round(Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false), 2, MidpointRounding.AwayFromZero).ToString();

                chkIsReversalEntry.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["IsReversalEntry"].ToString());
                if (chkIsReversalEntry.Checked == true)
                {
                    chkIsReversalEntry.Enabled = false;
                    btnSave.Enabled = false;
                    btnSaveReversalEntry.Enabled = false;
                }
                else
                {
                    chkIsReversalEntry.Enabled = true;
                    btnSave.Enabled = true;
                    btnSaveReversalEntry.Enabled = true;

                }
                txtReversalEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherNoRef"].ToString();


                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDateRef"] == DBNull.Value)
                {
                    dtpReversalEntryDate.SelectedDate = null;
                }
                else
                {
                    if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDateRef"]) == objLogin_Information.NullDate)
                    {
                        dtpReversalEntryDate.SelectedDate = null;
                    }
                    else
                    {
                        dtpReversalEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDateRef"].ToString());

                    }
                }
                //dtpReversalEntryDate.SelectedDate = (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDateRef"].ToString()==null?objLogin_Information.NullDate: Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDateRef"].ToString())));

                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                txtVoucherno1.ReadOnly = true;    //rupesh
                imgbtnVoucherNo1.Enabled = false;
                btnCopyFrom.Enabled = false;
                lblVoucher1.Font.Bold = false;
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count.ToString();
                // chkIsReversalEntry.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = null;
                //hdfVoucherNo1.Value = (ViewState["JVProvisionID"] == null ? "0" : ViewState["JVProvisionID"]).ToString();
                //hdfReferenceID.Value = (ViewState["ReferenceID"] == null ? "0" : ViewState["ReferenceID"]).ToString();
                //Search_CostCenter_From_Reference();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                //Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["VoucherTypeSoftwareSubComponentID"] = cmbVoucherType.SelectedValue;
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherNo"] = txtVoucherno.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JournalVoucherDate"] = dtpVoucherdate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"] = dtpReferenceEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["FI_ACC_TVoucher_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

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
                ViewState["JVProvisionID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["varBaseAmount"] = 0;
                // cmbVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbVoucherType.Enabled = true;
                btnAccountEffect.Visible = false;
                // btnExport.Visible = false;
                // btnExprtToExcel.Visible = false;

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
                //add by rupesh 
                chkIsReversalEntry.Checked = false;
                chkIsReversalEntry.Enabled = false;
                dtpReversalEntryDate.Enabled = false;
                dtpReversalEntryDate.SelectedDate = null;
                txtReversalEntryNumber.Text = "";
                txtReversalEntryNumber.Enabled = false;
                btnSaveReversalEntry.Enabled = false;
                btnSave.Enabled = false;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    SetDateCulture();
                    Set_Default_Value_In_Controls();
                }

                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToInt16(cmbVoucherType.SelectedValue), false);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, 0, false);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = null;

                hdfSearchComponent.Value = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_ACC_TVoucher_DataAdapter"] = null;
                ViewState["FI_ACC_TVoucher_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                cmbVoucherType.SelectedValue = "0";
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
               int varJVProvisionID,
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
                if (varJVProvisionID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJournalVoucherDetailInformation);
                    ViewState["FI_ACC_TVoucher_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["FI_ACC_TVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varJVProvisionID == 0 && varFromPageLoad == false)
                {
                    (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["FI_ACC_TVoucher_Detail_Original"] = (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    int varFromCopyVoucherType = 0;
                    if (cmbVoucherType.SelectedValue == "1" || cmbVoucherType.SelectedValue == "0")
                    {
                        varFromCopyVoucherType = 1;
                    }
                    else
                    {
                        varFromCopyVoucherType = 2;
                        varVoucherTypeSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers);
                    }
                    //Grid New Code
                    //*** Screen wise changes for parameter

                    SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_TJvprovision_Search_Detail_Information(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJVProvisionID, varVoucherTypeSoftwareSubComponentID, varFromCopy, varFromCopyVoucherType);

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

                if (chkIsReversalEntry.Checked == true)
                {
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalEntryDate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                else
                {
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpVoucherdate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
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
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJournalVoucherDetailInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], pconst_grdJournalVoucherDetailInformation_ColIndex_JVProvisionDetailID, pconst_grdJournalVoucherDetailInformation_ColIndex_Delete, false,
                    pconst_grdJournalVoucherDetailInformation_ColIndex_AccrualID,
                    pconst_grdJournalVoucherDetailInformation_ColIndex_GeneralLedgerAccountID,
                    pconst_grdJournalVoucherDetailInformation_ColIndex_CurrencyID, pconst_grdJournalVoucherDetailInformation_ColIndex_Amount) == false)
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                decimal vatDebit = 0;
                decimal varCredit = 0;
                decimal varTotalDebitCredit = 0;
                vatDebit = Math.Round((Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                varCredit = Math.Round((Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                varTotalDebitCredit = vatDebit - varCredit;

                //if (varTotalDebitCredit != 0)
                //{
                //    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherDetailInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                // account checking for voucher
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                    {
                        string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
                        string[] stringArray = varValidate.Split(',');
                        int pos = Array.IndexOf(stringArray, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"].ToString());
                        if (pos > -1)
                        {

                        }
                        else
                        {
                            if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]),
                            Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_CurrencyID.Remove(pconst_grdJournalVoucherDetailInformation_CurrencyID.Length - 1)]),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount), 0,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID]),
                            Convert.ToDateTime(dtpVoucherdate.SelectedDate),
                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                            {
                                ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].ToString()) == 0 &&
                        //    (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"].ToString()) != "")
                        //{
                        //    objWS_Finance = new WS_DentaSoft.WS_Finance();
                        //}
                    }
                }

                int varCopyFromVoucherType = 0;
                int SoftwareSubComponentID = 0;
                if (cmbVoucherType.SelectedValue == "1" || cmbVoucherType.SelectedValue == "0")
                {
                    varCopyFromVoucherType = 1;
                    SoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision);
                }
                else if (cmbVoucherType.SelectedValue == "2")
                {
                    varCopyFromVoucherType = 2;
                    SoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher);
                }

                //  <<<<<<<<<<<cost center related validations
                var countofgridtables = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                    {
                        int varCustomerDebitCreditNoteWOInvDetailID;
                        decimal varAmount;
                        varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID]);
                        varAmount = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1)]), 2);

                        string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
                        string[] stringArray = varValidate.Split(',');

                        int pos = Array.IndexOf(stringArray, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"].ToString());
                        if (pos > -1)
                        {
                            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null) || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(SoftwareSubComponentID), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false, varCopyFromVoucherType);

                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    if ((chkIsReversalEntry.Checked == false))
                                    {

                                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0)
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
                            }
                            else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();

                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    if ((chkIsReversalEntry.Checked == false))
                                    {
                                        if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0))
                                        {
                                            ajxmngr.Alert("Please Provide Cost Center");
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            bool varIsExist = false;
                            varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            if (varIsExist == false)
                            {
                                ajxmngr.Alert("Cost Center Mandatory not checked in general ledger master.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                            //bob
                            if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();

                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    if ((chkIsReversalEntry.Checked == false))
                                    {
                                        if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0))
                                        {
                                            ajxmngr.Alert("Please Provide Cost Center");
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                           else if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null) || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(SoftwareSubComponentID), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false, varCopyFromVoucherType);
                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {
                                    if ((chkIsReversalEntry.Checked == false))
                                    {
                                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0)
                                        {
                                            ajxmngr.Alert("Please Provide Cost Center");
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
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
                            else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(SoftwareSubComponentID), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false, varCopyFromVoucherType);
                                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                {

                                    if ((chkIsReversalEntry.Checked == false))
                                    {
                                        if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0) && varIsExist == true)
                                        {
                                            ajxmngr.Alert("Please Provide Cost Center");
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                                        {
                                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }
                }


                // Voucher Copy from button validation
                if (cmbVoucherType.SelectedValue == "2" && txtVoucherno1.Text != "")
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_AccrualID.Remove(pconst_grdJournalVoucherDetailInformation_AccrualID.Length - 1, 1)]) == 0)
                            {
                                ajxmngr.Alert("Please Select Transaction Type");
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_AccrualID);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //  new Cost center start

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Delete]) == false)
                //    {
                //        int varCustomerDebitCreditNoteWOInvDetailID;
                //        decimal varAmount;
                //        varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID]);
                //        varAmount = Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1)]), 2);

                //        bool varIsExist = false;
                //        varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID.Remove(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID.Length - 1)]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                //        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
                //        {
                //            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                //            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varCustomerDebitCreditNoteWOInvDetailID, false);
                //            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                //            {
                //                if ((chkIsReversalEntry.Checked == false))
                //                {
                //                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0 && varIsExist == true)
                //                    {
                //                        ajxmngr.Alert("Please Provide Cost Center");
                //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                    }
                //                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                //                    {
                //                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //                        {
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    }
                //                }



                //            }
                //        }
                //        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == true)
                //        {
                //            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                //            {
                //                if ((chkIsReversalEntry.Checked == false))
                //                {
                //                    if (((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0) && varIsExist == true)
                //                    {
                //                        ajxmngr.Alert("Please Provide Cost Center");
                //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                    }
                //                    if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherDetailInformation_DebitCreditID, pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //                    {
                //                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, i, pconst_grdJournalVoucherDetailInformation_CostCenter, true);
                //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                    }
                //                }

                //            }
                //        }
                //    }
                //}

                // new Cost center end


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
            int varJVProvisionID,
            int varReferenceID,
            bool varFromPageLoad,
            short varVoucherTypeSoftwareSubComponentID,
            bool varFromCopy

           )
        {
            try
            {
                if (Search_Detail_Information(varJVProvisionID, varReferenceID, varFromPageLoad, varVoucherTypeSoftwareSubComponentID, varFromCopy) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJournalVoucherDetailInformation.DataSource = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];
                    grdJournalVoucherDetailInformation.VirtualItemCount = (ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0].Rows.Count;



                    grdJournalVoucherDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                        string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
                        string[] stringArray = varValidate.Split(',');

                        int pos = Array.IndexOf(stringArray, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedValue);

                        if (pos > -1)
                        {
                        }
                        else
                        {
                            if ((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "0")
                            {
                                varCompulsary_Column_UniqueName = pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, e.Item.ItemIndex, pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode, false);
                                e.Canceled = true;
                            }
                        }

                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID] = 0;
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

                txtDebitBaseamount.Text = Math.Round((Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), "Amount", pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero).ToString();//Vivek
                txtCreditbaseamount.Text = Math.Round((Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), "Amount", pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero).ToString();//Vivek
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        public static decimal Get_Total_For_Debit_Credit(DataTable SQL_MyDataTable, BL_Common.Common.Enum_DebitCredit enumCalculateTotalFor_DebitCredit, string varDRCR_Column_UniqueName, string varAmount_Column_UniqueName, string varDelete_Column_UniqueName, bool varIgnore_Delete_Column)
        {
            Decimal varTotalAmount = 0;
            for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
            {
                if (Convert.ToByte(SQL_MyDataTable.Rows[i][varDRCR_Column_UniqueName]) == (byte)enumCalculateTotalFor_DebitCredit)
                {
                    if (varIgnore_Delete_Column == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(SQL_MyDataTable.Rows[i][varAmount_Column_UniqueName]) * Convert.ToDecimal(SQL_MyDataTable.Rows[i][pconst_grdJournalVoucherDetailInformation_ExchangeRate.Remove(pconst_grdJournalVoucherDetailInformation_ExchangeRate.Length - 1)]);
                    }
                    else
                    {
                        if (Convert.ToBoolean(SQL_MyDataTable.Rows[i][varDelete_Column_UniqueName]) == false)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDecimal(SQL_MyDataTable.Rows[i][varAmount_Column_UniqueName]) * Convert.ToDecimal(SQL_MyDataTable.Rows[i][pconst_grdJournalVoucherDetailInformation_ExchangeRate.Remove(pconst_grdJournalVoucherDetailInformation_ExchangeRate.Length - 1)]);
                        }
                    }
                }
            }
            return varTotalAmount;
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJournalVoucherDetailInformation_AccrualID)
                {
                    ajxmngr.Alert("Please Provide Transaction Type .");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherDetailInformation, varItemIndex, pconst_grdJournalVoucherDetailInformation_AccrualID, false);
                }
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

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingType.Text = "";
                }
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
        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingType.SelectedValue == ""))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblVoucherNo.Font.Bold = true;
                lblVoucherNo.Font.Italic = true;
                rqfvVoucherno.Enabled = true;
            }
            else
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblVoucherNo.Font.Bold = false;
                lblVoucherNo.Font.Italic = false;
                rqfvVoucherno.Enabled = false;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
        }

        #endregion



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


            if (My_DataRow["description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
                Set_Numbering_System_ViewState();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, txtVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID,
            //    out My_DataRow, 
            //    BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtVoucherno.Text.Trim(),
            //    "", Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), 0, 0, 0);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, txtVoucherno.Text.Trim(),
                true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, 0, txtVoucherno.Text.Trim(),
                Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), "",
                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), "");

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
            if (sender == txtOrganizationUnitCode)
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTranasctionType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MIS_ACCRUAL_SETUP, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);

            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVoucherType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Voucher_Type, false, true);

        }

        //Grid New Code

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, txtVoucherno, txtVoucherno.ID, imgbtnVoucherNo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtVoucherno1, txtVoucherno1.ID, imgbtnVoucherNo1.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, hlnkHelp);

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

                    // ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
                    //scriptManager.RegisterPostBackControl(this.btnAccountEffect);
                    // scriptManager.RegisterPostBackControl(FindControl("gridBtnExcel"));
                    Fill_Combo();
                    //cmbVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["JVProvisionID"] = 0;
                    ViewState["varBaseAmount"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["PartyID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["VoucherTypeID_Old"] = 0;
                    ViewState["VoucherType"] = 0;

                    SetDateCulture();
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, 0, false);
                    //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["VoucherID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToInt16(cmbVoucherType.SelectedValue), false);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //SetRelatedButtonsAttributes();
                    Page_Locking_Setup();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJournalVoucherDetailInformation, null);


                    btnAccountEffect.Visible = false;
                    //btnExport.Visible = false;
                    // btnExprtToExcel.Visible = false;
                    chkIsReversalEntry.Enabled = false;
                    dtpReversalEntryDate.Enabled = false;
                    txtReversalEntryNumber.Enabled = false;
                    btnSaveReversalEntry.Enabled = false;

                    ViewState["Const_Common_fi_acc_TJVProvision"] = objWS_Finance.Get_JVProvision_Validation();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtVoucherno.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    else
                    {
                        //cmbVoucherType.SelectedValue = "1024";
                        //ViewState["VoucherType"] = "1024";
                        //cmbVoucherType_SelectedIndexChanged(null, null);
                    }


                    Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = null;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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
            objWS_Finance = new WS_DentaSoft.WS_Finance();

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //if ((bool)ViewState["ScreenInEditMode"] == true)
                //{

                //    ajxmngr.Alert("Update Not Allow Only Delete Records");
                //    return;
                //}

                if ((chkIsReversalEntry.Checked))
                {
                    ajxmngr.Alert("Edit Not Allowed for Reversal Entry.");
                    return;
                }
                if ((txtReversalEntryNumber.Text != ""))
                {
                    ajxmngr.Alert("Edit Not Allowed if Reversal Entry Done.");
                    return;
                }


                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    string varJournalVoucherNo;
                    int varJVProvisionID;
                    int varJournalvoucherReferenceID;
                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {



                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TVoucher_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.FI_ACC_TJvprovision_Update(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision,
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JVProvisionID"],
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"],
                                txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(),
                                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtParticulars.Text, objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"], 0, (ViewState["FI_ACC_TVoucher_Detail"] as DataSet),
                                ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Copy()));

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
                            varError_Number = objWS_Finance.FI_ACC_TJvprovision_Insert(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue), txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (ViewState["FI_ACC_TVoucher_Detail"] as DataSet), Convert.ToDateTime(dtpReversalEntryDate.SelectedDate), chkIsReversalEntry.Checked, "", false, out varJournalVoucherNo, out varJVProvisionID, out varJournalvoucherReferenceID,
                             ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Copy())
                                );

                            //$$$ If insert into database is sucessful--
                            if (varError_Number == 0)
                            {
                                ViewState["Transactionnumber"] = varJournalVoucherNo;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                Set_Operation_Button();
                                txtVoucherno1.Text = "";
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
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            cmbVoucherType.SelectedValue = "0";  //Search for Jv Provision Page

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Finance.FI_ACC_TJvprovision_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, Convert.ToByte(objLogin_Information.OrganizationLanguageID),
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
                    SearchResult = objWS_Finance.FI_ACC_TJvprovision_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID,
                        //Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue),
                        0,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue), txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), txtParticulars.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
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

                    //chkIsReversalEntry.Enabled = true;
                    decimal vatDebit = 0;
                    decimal varCredit = 0;
                    decimal varTotalDebitCredit = 0;
                    vatDebit = Math.Round((Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                    varCredit = Math.Round((Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false)), 2, MidpointRounding.AwayFromZero);
                    varTotalDebitCredit = vatDebit - varCredit;

                    //if (varTotalDebitCredit != 0)
                    //{
                    //    ajxmngr.Alert("Please reverify entry as debit and credit amount is mismatched");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    //}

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
            if (txtReversalEntryNumber.Text != "")
            {
                ajxmngr.Alert("Please First delete the Reverersal Entry Reference");
                return;
            }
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
                    int varDeletedJVProvisionID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["JVProvisionID"].ToString());
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Finance.FI_ACC_TJvprovision_Delete(varDeletedJVProvisionID, varReferenceID,
                            //Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? "0" : cmbVoucherType.SelectedValue)
                            0
                            );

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
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
                (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;

                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685476.5807;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;



                (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).Width = 160;

                if (Convert.ToByte(((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                RadComboBox combo = (RadComboBox)item.FindControl("cmbInvoiceNo");

                if (((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0")
                {
                    (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }

                // if (((item[pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Controls[0] as RadNumericTextBox).Text) != "0")
                // {
                // (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).Enabled = false;
                string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
                string[] stringArray = varValidate.Split(',');

                int pos = Array.IndexOf(stringArray, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedValue);
                if (pos > -1)
                {
                    (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = true;
                }
                //}
                ViewState["RowIndex"] = grdJournalVoucherDetailInformation.Items.Count;



                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox), (item[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox));

            }
            //if ((e.Item.OwnerTableView.IsItemInserted || grdJournalVoucherDetailInformation.EditIndexes.Count > 0) && e.Item is GridCommandItem)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;

            //    GridCommandItem commandItem = (GridCommandItem)e.Item;
            //    //(commandItem[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).Enabled = false;
            //    string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
            //    string[] stringArray = varValidate.Split(',');

            //    int pos = Array.IndexOf(stringArray, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedValue);
            //    if (pos > -1)
            //    {
            //        (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = false;
            //    }
            //    else
            //    {
            //        (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = true;
            //    }
            //    TextBox txt = (TextBox)commandItem.FindControl(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode);
            //    txt.Enabled = true;
            //}
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdJournalVoucherDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName))
            //{
            //    if (Convert.ToInt32(grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Text == "" ? "0" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Text) != 0
            //        //&& (grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_PartyNature].Text == "" ? "" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_PartyNature].Text) != ""
            //        //&& (Convert.ToDecimal(grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Text == "" ? "0" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Text) <= 0)
            //        && ((e.CommandName == RadGrid.EditCommandName))
            //        )
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("Edit Not Allowed First Delete Records.");
            //        return;
            //    }
            //}
            // InitInsert
            //if ((bool)ViewState["ScreenInEditMode"] == true && (e.CommandName== RadGrid.InitInsertCommandName))
            //{
            //    e.Canceled = true;
            //    ajxmngr.Alert("Add new Record Not Allowed.");
            //    return;
            //}



            //if ((e.CommandName == RadGrid.EditCommandName))
            //{
            //    if (Convert.ToInt32(grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Text == "" ? "0" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Text) != 0
            //        //&& (grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_PartyNature].Text == "" ? "" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_PartyNature].Text) != ""
            //        //&& (Convert.ToDecimal(grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Text == "" ? "0" : grdJournalVoucherDetailInformation.Items[e.Item.ItemIndex][pconst_grdJournalVoucherDetailInformation_RefDocBalanceAmount].Text) <= 0)
            //        && ((e.CommandName == RadGrid.EditCommandName))
            //        )
            //    {
            //        hdfVoucherNo1.Value = (ViewState["JVProvisionID"] == null ? "0" : ViewState["JVProvisionID"]).ToString();
            //        hdfReferenceID.Value = (ViewState["ReferenceID"] == null ? "0" : ViewState["ReferenceID"]).ToString();
            //        Search_CostCenter_From_Reference();
            //    }
            //}

            if (e.CommandName == "Edit")// CommandName of LinkButton
            {
                GridDataItem item = (GridDataItem)e.Item;
                ViewState["GLCode"] = item["GeneralLedgerAccountCode"].Text;
                ViewState["GLID"]=item["GeneralLedgerAccountID"].Text;
                // access the value in column using 'UniqueName' of that column       
            } 

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                if ((chkIsReversalEntry.Checked))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed for Reversal Entry.");
                    return;
                }
                if ((txtReversalEntryNumber.Text != ""))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed if Reversal Entry Done.");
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

                    //if (cmbVoucherType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["FI_ACC_TVoucher_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                    //    e.Canceled = true;
                    //}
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
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation("*", (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox), (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox), (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as TextBox));

                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(DebitCredit);

                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(DebitCredit);

                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(DebitCredit);

                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Currency);

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)["ExchangeRate"].Controls[0] as TextBox), ((e.Item as GridEditableItem)["Amount"].Controls[0] as TextBox), ((e.Item as GridEditableItem)["BaseAmount"].Controls[0] as TextBox));

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Accrual);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).MarkFirstMatch = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).Filter = Telerik.Web.UI.RadComboBoxFilter.Contains;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbTranactionType_SelectedIndexChanged);


            }
        }

        protected void cmbTranactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (cmbVoucherType.SelectedValue == "2" && txtVoucherno1.Text != "")  // For Copy From Genral Voucher
            {
                string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
                string[] stringArray = varValidate.Split(',');
                int pos = Array.IndexOf(stringArray, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedValue);
                if (pos > -1)
                {
                    ajxmngr.Alert("can not be select non GL Transaction Type.");
                    (sender as RadComboBox).Text = "";
                    (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox));
                }
                else
                {
                    (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                //(item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = Convert.ToString(ViewState["GLCode"]);
                // (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(ViewState["GLID"]);
                
            }
            else
            {

                if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (sender as RadComboBox).SelectedItem == null)
                {
                    (sender as RadComboBox).Text = "";
                    (sender as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ajxmngr.Alert("Please Select Transaction Type ");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox));
                }
            }

        }

        protected void Check_Currency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmb = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            //TextBox txtBaseAmt = varGridEditableItem["BaseAmount"].Controls[0] as TextBox;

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

                //txtBaseAmt.Text = txtAmount.Text;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), Convert.ToByte(cmb.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmb.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));//Vivek
                txtExchangeRate.Enabled = true;
                //txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();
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
            //TextBox txtBaseAmt = varGridEditableItem["BaseAmount"].Controls[0] as TextBox;
            RadComboBox cmb = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            if (txtAmount.Text != "")
            {
                txtAmount.Text = Math.Round(Convert.ToDecimal(txtAmount.Text), 2).ToString();
                txtExchangeRate.Text = Math.Round(Convert.ToDecimal(txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text), 4).ToString();

                string varBaseAmount = "0";
                varBaseAmount = Math.Round((Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)), 2).ToString();//Vivek
                ViewState["varBaseAmount"] = varBaseAmount;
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
                        if (txtAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType && txtExchangeRate.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);
                        }
                    }


                    if (txtExchangeRate.Enabled == false && txtAmount.Text != "0")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Remark].Controls[0] as TextBox);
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
            RadComboBox cmbDebitCreditID = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpContradate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpContradate.SelectedDate.ToString()))), objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance,
            //    (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
            //    (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
            //    HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()),
            //    out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
            //    objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
            //    objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(),
            //    objLogin_Information.LoginCompanyChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account, false, 0, 0, 0);


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
                (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                 HttpUtility.UrlEncode(pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode.ToString()),
                 out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount,
                 objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                 objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(),
                objLogin_Information.LoginCompanyChartOfAccountID, 0, false, 0, 0, 0);



            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);
            (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());

            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToByte((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false; ;
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.Solid;
            }
            else
            {
                Check_Currency((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox), new EventArgs());
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
            }

            if ((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
            }

            if (((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                //BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdJournalVoucherDetailInformation, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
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
        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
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
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                Set_Grid_Value_From_DataSet(0, 0, true, 0, false);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = null;
                            }
                            else
                            {
                                //cmbVoucherType.SelectedValue = ViewState["VoucherType"].ToString();
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                            }
                            ViewState["ConfirmationPostBack_RefDocCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbVoucherType.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtVoucherno.Text = ViewState["Transactionnumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = null;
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJournalVoucherDetailInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == 0)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                }
                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false;
                                                }
                                                else
                                                {
                                                    Check_Currency(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox), new EventArgs());
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = true;
                                                }
                                                if ((((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "0")
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                                }

                                                if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherDetailInformation_SupplierInvNo].Controls[0] as TextBox));
                                                }
                                            }
                                            break;
                                        }
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfOrganizationUnitID);
                                                    varControlArrayList.Add(txtOrganizationUnitCode);
                                                    varControlArrayList.Add(txtOrganizationUnit);
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfOrganizationUnitID.Value != "")
                                                    {
                                                        ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                        ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                        ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                        {
                                                            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        }
                                                        else
                                                        {
                                                            txtNumberingType.Text = "";
                                                        }
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                        cmbNumberingType.Items.Clear();
                                                        cmbNumberingType.SelectedValue = "";
                                                        txtNumberingType.Text = "";
                                                    }
                                                }
                                        }
                                        break;//case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision:
                                        {
                                            if (varSearchComponent[2].ToString() == txtVoucherno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfVoucherNo);
                                                varControlArrayList.Add(hdfReferenceID);
                                                varControlArrayList.Add(txtVoucherno);
                                                varControlArrayList.Add(dtpVoucherdate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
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
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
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
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.LoginLanguageID, true);
        }







        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varCustomerDebitCreditNoteWOInvDetailID, varAccrualID;
            byte varCurrencyID;
            decimal varAmount, varExchangeRate;
            string varAmountCode;

            //varAccountID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox).Text));
            varCustomerDebitCreditNoteWOInvDetailID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_JVProvisionDetailID].Controls[0] as RadNumericTextBox).Text);
            varCurrencyID = Convert.ToByte((item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue);
            varExchangeRate = Convert.ToDecimal((item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text));

            varAccrualID = Convert.ToInt32((item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox).SelectedValue);
            varAmountCode = Convert.ToString((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text);

            if (
                (item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled != false
                && (varAmountCode == ""))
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox));
                return;
            }
            else if (varAmount == 0)
            {
                ajxmngr.Alert("Please Provide Amount .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJournalVoucherDetailInformation_Amount].Controls[0] as RadNumericTextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + 0 + "," + Convert.ToInt32(ViewState["JVProvisionID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varCustomerDebitCreditNoteWOInvDetailID + ",'" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + 0 + ",false)", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow_JVProvision(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision) + "," + varAccrualID + "," + Convert.ToInt32(ViewState["JVProvisionID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varCustomerDebitCreditNoteWOInvDetailID + ",'" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + 0 + ",false)", true);
        }
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountDetails_Information(Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), txtVoucherno.Text);
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("Account Details Not found..");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno1);
                    return;
                }
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                // grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                DataTable table;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                //table1 = SQL_MyDataSet_Detail_Information.Tables[1];costCenterCredit, costCenterDebit;
                object sumObject, sumObject1;
                sumObject = table.Compute("Sum(CCLocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(CCLocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal((sumObject == System.DBNull.Value ? 0 : sumObject)), 0)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal((sumObject1 == System.DBNull.Value ? 0 : sumObject1)), 0)).ToString();
                //if (table1.Rows.Count != 0)
                //{
                //    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                //    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                //    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                //    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                //}
                grdAccountEffect.DataBind();
                // grdCostCenterEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void grdAccountEffect_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_AccountDetails_Information(Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), txtVoucherno.Text);

            DataTable dt = new DataTable();
            dt = ds.Tables[0].Copy();
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountEffect.DataSource = dt;
            }
        }

        protected void grdAccountEffect_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdAccountEffect.Rebind();
        }
        protected void btnExports_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_AccountDetails_Information(Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), txtVoucherno.Text);


            if (ds.Tables.Count > 0)
            {
                // Condition to check if dataset tables contains data or not
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = ds.Tables[0].Copy();
                    //dt.Columns.Remove("Edit");
                    //dt.Columns.Remove("Delete");
                    //dt.Columns.Remove("EmployeeAttendanceID");
                    dt.Columns.Remove("GeneralLedgerAccountID");
                    dt.Columns.Remove("CurrencyID");
                    dt.Columns.Remove("AllowOtherCurrency");
                    dt.Columns.Remove("AccrualID");
                    dt.Columns.Remove("CreditDebitID");

                    dt.Columns.IndexOf("GeneralLedgerAccountCode");

                    string FileName = "AccountDetails" + "_" + txtVoucherno.Text;
                    string attachment = "attachment; filename=" + FileName + ".xls";
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                    HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                    string sTab = "";
                    foreach (DataColumn dc in dt.Columns)
                    {
                        if (dc.ColumnName == "GeneralLedgerAccountCode")
                        {
                            dc.ColumnName = "AccountCode";
                        }
                        if (dc.ColumnName == "GeneralLedgerAccount")
                        {
                            dc.ColumnName = "Account";
                        }
                        if (dc.ColumnName == "CreditDebit")
                        {
                            dc.ColumnName = "Cr/Dr";
                        }
                        if (dc.ColumnName == "AccrualDec")
                        {
                            dc.ColumnName = "Transaction Type";
                        }
                        if (dc.ColumnName == "CCAmount")
                        {
                            dc.ColumnName = "CostCenterAmount";
                        }
                        if (dc.ColumnName == "CCLocalAmount")
                        {
                            dc.ColumnName = "Cost Center Amount in Local";
                        }
                        if (dc.ColumnName == "LocalAmount")
                        {
                            dc.ColumnName = "Amount in Local";
                        }
                        HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                    int i;
                    foreach (DataRow dr in dt.Rows)
                    {
                        sTab = "";
                        string varValue = "";
                        for (i = 0; i < dt.Columns.Count; i++)
                        {
                            if (dt.Columns[i].ColumnName == "ExchangeRate")
                            {
                                varValue = (Convert.ToDecimal(dr[i])).ToString();
                            }
                            varValue = dr[i].ToString();
                            HttpContext.Current.Response.Write(sTab + varValue);
                            sTab = "\t";
                        }
                        HttpContext.Current.Response.Write("\n");
                    }
                    HttpContext.Current.Response.End();
                    //Response.Flush();
                    //HttpContext.Current.ApplicationInstance.CompleteRequest();
                    //// }
                    //Response.Clear();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                    ajxmngr.Alert("Nothing To Export");
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                ajxmngr.Alert("Nothing To Export");
            }
            //ds = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];


        }


        protected string Delete_Confirm_From_DataSet(DataSet Sql_MyDataSet)
        {
            string varReturnVal = string.Empty;
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    //if (Sql_MyDataSet.Tables[0].Rows[i]["PartyNature"].ToString() == "12098")
                    //{
                    //    varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()));
                    //}
                    //else if (Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "12210")
                    //{
                    //    varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()));
                    //}
                    //else
                    //{
                    //    varReturnVal = objWS_Finance.FI_ACC_TVoucher_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 1, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()));
                    //}
                }
            }
            catch (Exception ex)
            {
                varReturnVal = "";
                ajxmngr.Alert(ex.Message);

                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
            return varReturnVal;
        }


        protected void btnCopyFrom_Click(object sender, EventArgs e)
        {
            try
            {

                int varCopyFromType = 0;
                if (txtVoucherno1.Text == "")
                {
                    ajxmngr.Alert("Please Provide Reference Voucher no");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno1);
                    return;
                }
                if (cmbVoucherType.SelectedValue == "1" || cmbVoucherType.SelectedValue == "0")
                {
                    varCopyFromType = 1;
                }
                else
                {
                    varCopyFromType = 2;
                }

                //Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), false, Convert.ToInt16(cmbVoucherType.SelectedValue), true);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), false, 0, true);
                txtDebitBaseamount.Text = Math.Round(Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false), 2, MidpointRounding.AwayFromZero).ToString();
                txtCreditbaseamount.Text = Math.Round(Get_Total_For_Debit_Credit((ViewState["FI_ACC_TVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherDetailInformation_DebitCreditID.Remove(pconst_grdJournalVoucherDetailInformation_DebitCreditID.Length - 1), pconst_grdJournalVoucherDetailInformation_Amount.Remove(pconst_grdJournalVoucherDetailInformation_Amount.Length - 1), pconst_grdJournalVoucherDetailInformation_Delete, false), 2, MidpointRounding.AwayFromZero).ToString();
                Search_CostCenter_From_Reference();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCopyFrom);
            }
        }




        public void Search_CostCenter_From_Reference()
        {
            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_CC = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];


            int varCopyFromVoucherType = 0;
            int SoftwareSubComponentID = 0;
            if (cmbVoucherType.SelectedValue == "1" || cmbVoucherType.SelectedValue == "0")
            {
                varCopyFromVoucherType = 1;
                SoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision);
            }
            else if (cmbVoucherType.SelectedValue == "2")
            {
                varCopyFromVoucherType = 2;
                SoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher);
            }
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] == null)
                {
                    SQL_MyDataSet_Detail_Information_CC = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(SoftwareSubComponentID), Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID_Old"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID_Old"].ToString()), true, varCopyFromVoucherType);
                    SQL_MyDataSet_Detail_Information_CC.Tables[0].TableName = i.ToString(); //ViewState["RowIndex"].ToString();
                    Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = SQL_MyDataSet_Detail_Information_CC;
                }
                else if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Contains(i.ToString()) == false)
                {
                    SQL_MyDataSet_Detail_Information_CC = objWS_General.Common_CostCenterDetail_Search_JVProvision(0, Convert.ToInt16(SoftwareSubComponentID), Convert.ToInt32(hdfVoucherNo1.Value), Convert.ToInt32(hdfReferenceID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID_Old"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID_Old"].ToString()), true, varCopyFromVoucherType);
                    SQL_MyDataSet_Detail_Information_CC.Tables[0].TableName = i.ToString();//ViewState["RowIndex"].ToString();
                    (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information_CC.Tables[i.ToString()].Copy());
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
                if (objWS_Report.Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["JVProvisionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JVProvisionID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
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

            if (dtpVoucherdate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision), Convert.ToInt32(objLogin_Information.LoginUserID), dtpVoucherdate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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

        protected void dsAccrualID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAccrualID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MIS_ACCRUAL_SETUP, objLogin_Information.LoginLanguageID, true);
        }


        protected void Check_Accrual(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmb = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_AccrualID].Controls[0] as RadComboBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string varValidate = ViewState["Const_Common_fi_acc_TJVProvision"].ToString();
            string[] stringArray = varValidate.Split(',');

            int pos = Array.IndexOf(stringArray, cmb.SelectedValue);
            if (pos > -1)
            {
                if (cmbVoucherType.SelectedValue != "2" && txtVoucherno1.Text == "")
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                }

                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = false;

                if (Convert.ToByte((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Enabled = false; ;
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    Check_Currency((varGridEditableItem[pconst_grdJournalVoucherDetailInformation_CurrencyID].Controls[0] as RadComboBox), new EventArgs());
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }



                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_DebitCreditID].Controls[0] as RadComboBox));
            }
            else
            {
                if (cmbVoucherType.SelectedValue != "2" && txtVoucherno1.Text == "")
                {
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                }
                (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
        }


        protected void imgbtnVoucherNo1_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVoucherno1_TextChanged(sender, e);
        }

        protected void txtVoucherno1_TextChanged(object sender, EventArgs e)
        {

            //if (cmbVoucherType.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please select Voucher type");
            //    txtVoucherno1.Text = "";
            //    hdfVoucherNo1.Value = "";
            //    hdfReferenceID.Value = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            //    return;
            //}
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, txtVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID, out My_DataRow);
            //Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue)
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtVoucherno1.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno1.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtVoucherno1.Text.Trim(), "", 0, 0, 0, 0);
            if (cmbVoucherType.SelectedValue == "0")
            {
                //ajxmngr("Please select Voucher Type");
                ajxmngr.Alert("Please select Voucher Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                return;
            }

            if (cmbVoucherType.SelectedValue == "1" || cmbVoucherType.SelectedValue == "0")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, txtVoucherno1.Text.Trim(),
                true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno1.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, 0, txtVoucherno1.Text.Trim(),
                Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), "",
                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), "");
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, txtVoucherno1.Text.Trim(),
                true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno1.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, 0, txtVoucherno1.Text.Trim(),
                Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), "",
                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), "");
            }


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

        protected void dtpReversalEntryDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            DateTime varReversalEntry_Datetime = Convert.ToDateTime(dtpReversalEntryDate.SelectedDate);
            DateTime varVoucher_Datetime = Convert.ToDateTime(dtpVoucherdate.SelectedDate);
            if (dtpReversalEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide ReversalEntryDate");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalEntryDate);
            }
            else if (varReversalEntry_Datetime < dtpVoucherdate.SelectedDate)
            {
                dtpReversalEntryDate.SelectedDate = null;
                ajxmngr.Alert("Reversal Entry Date Should be greater than Voucher date ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalEntryDate);
            }

        }

        protected void btnSaveReversalEntry_Click(object sender, EventArgs e)
        {
            if (chkIsReversalEntry.Checked == false)
            {
                ajxmngr.Alert("Please checked  Reversal entry ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsReversalEntry);
                return;
            }
            if (dtpReversalEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Reversal Voucher Date ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalEntryDate);
                return;
            }

            //start rupesh
            objWS_Finance = new WS_DentaSoft.WS_Finance();

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    string varJournalVoucherNo;
                    int varJVProvisionID;
                    int varJournalvoucherReferenceID;
                    int varError_Number = 0;

                    try
                    {


                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Finance.FI_ACC_TJvprovision_Insert(Session,
                            BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision,
                            Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            objLogin_Information.LoginReferenceID, Convert.ToByte(objLogin_Information.LoginLanguageID),
                            Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue),
                            "", Convert.ToDateTime(dtpVoucherdate.SelectedDate),
                            txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate),
                            txtParticulars.Text.Trim(),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginUserID,
                            (bool)ViewState["AutomaticNumberingSystem"],
                            (ViewState["FI_ACC_TVoucher_Detail"] as DataSet),
                             Convert.ToDateTime(dtpReversalEntryDate.SelectedDate),
                            chkIsReversalEntry.Checked,
                             txtVoucherno.Text.Trim(),
                             true,
                            out varJournalVoucherNo, out varJVProvisionID, out varJournalvoucherReferenceID,
                         ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Copy())
                            );

                        //$$$ If insert into database is sucessful--
                        if (varError_Number == 0)
                        {
                            ViewState["Transactionnumber"] = varJournalVoucherNo;
                            BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                            ViewState["ConfirmationPostBack_Save"] = true;
                            Set_Operation_Button();
                            if (chkIsReversalEntry.Checked == true)
                            {
                                txtReversalEntryNumber.Text = "";
                                txtReversalEntryNumber.Enabled = false;
                                dtpReversalEntryDate.SelectedDate = null;
                                dtpReversalEntryDate.Enabled = false;
                                btnSave.Enabled = false;
                            }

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
            //end rupesh
            //btnSave_Click(sender, e);
        }

        protected void chkIsReversalEntry_CheckedChanged(object sender, EventArgs e)
        {

            if (chkIsReversalEntry.Checked == true)
            {
                dtpReversalEntryDate.Enabled = true;
                txtReversalEntryNumber.Enabled = true;
                btnSaveReversalEntry.Enabled = true;
            }
            else
            {
                dtpReversalEntryDate.Enabled = false;
                txtReversalEntryNumber.Enabled = false;
                btnSaveReversalEntry.Enabled = false;
            }
        }

        protected void cmbVoucherType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (cmbNumberingType.SelectedValue == "1")
            //{
            txtVoucherno1.Text = "";
            ViewState["FI_ACC_TVoucher_Detail"] = null;
            ViewState["FI_ACC_TVoucher_Detail_Original"] = null;
            Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] = null;
            //}
        }
    }
}