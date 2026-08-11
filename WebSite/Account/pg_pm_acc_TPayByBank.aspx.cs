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

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TPayByBank : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_TPayByBank = 0;
        const byte pconstDataSet_Table_FI_PM_TPayByBankDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdPayByBankDetailInformation_Edit = "Edit";
        const string pconst_grdPayByBankDetailInformation_Delete = "Delete";
        const string pconst_grdPayByBankDetailInformation_PayByBankDetailID = "PayByBankDetailID";
        const string pconst_grdPayByBankDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdPayByBankDetailInformation_PayByBankID = "PayByBankID";
        const string pconst_grdPayByBankDetailInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdPayByBankDetailInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdPayByBankDetailInformation_RefDocID = "RefDocID";
        const string pconst_grdPayByBankDetailInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdPayByBankDetailInformation_RefDocNo = "RefDocNo";
        const string pconst_grdPayByBankDetailInformation_RefDocDate = "RefDocDate";
        const string pconst_grdPayByBankDetailInformation_BankDetailID = "BankDetailID#";
        const string pconst_grdPayByBankDetailInformation_BankDetailCode = "BankDetailCode@";
        const string pconst_grdPayByBankDetailInformation_BankDetail = "BankDetail$";
        const string pconst_grdPayByBankDetailInformation_CurrencyID = "CurrencyID";
        const string pconst_grdPayByBankDetailInformation_Currency = "Currency";
        const string pconst_grdPayByBankDetailInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdPayByBankDetailInformation_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdPayByBankDetailInformation_Amount = "Amount#";
        const string pconst_grdPayByBankDetailInformation_BalanceOnVoucherEntry = "BalanceOnVoucherEntry#";

        const string pconst_grdPayByBankDetailInformation_InstrumentNo = "InstrumentNo";
        const string pconst_grdPayByBankDetailInformation_InstrumentNo1 = "InstrumentNo1";
        const string pconst_grdPayByBankDetailInformation_PayDate = "PayDate";
        const string pconst_grdPayByBankDetailInformation_PayMode = "PayMode";
        const string pconst_grdPayByBankDetailInformation_Payee = "Payee";
        const string pconst_grdPayByBankDetailInformation_Payee1 = "Payee1";
        const string pconst_grdPayByBankDetailInformation_Remark = "Remark";
        const string pconst_grdPayByBankDetailInformation_Remark1 = "Remark1";
        const string pconst_grdPayByBankDetailInformation_Createdby = "Createdby";
        const string pconst_grdPayByBankDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdPayByBankDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdPayByBankDetailInformation_ModificationDate = "ModificationDate";


        const int pconst_grdPayByBankDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdPayByBankDetailInformation_ColIndex_PayByBankDetailID = 2;
        const int pconst_grdPayByBankDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdPayByBankDetailInformation_ColIndex_PayByBankID = 4;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocSoftwareSubComponentID = 5;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocSoftwareSubComponent = 6;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocID = 7;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocNo = 9;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocDate = 10;
        const int pconst_grdPayByBankDetailInformation_ColIndex_BankDetailID = 11;
        const int pconst_grdPayByBankDetailInformation_ColIndex_BankDetailCode = 12;
        const int pconst_grdPayByBankDetailInformation_ColIndex_BankDetail = 13;
        const int pconst_grdPayByBankDetailInformation_ColIndex_CurrencyID = 14;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocAmount = 15;
        const int pconst_grdPayByBankDetailInformation_ColIndex_RefDocBalanceAmount = 16;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Amount = 17;
        const int pconst_grdPayByBankDetailInformation_ColIndex_BalanceOnVoucherEntry = 18;
        const int pconst_grdPayByBankDetailInformation_ColIndex_InstrumentNo = 19;
        const int pconst_grdPayByBankDetailInformation_ColIndex_InstrumentNo1 = 20;
        const int pconst_grdPayByBankDetailInformation_ColIndex_PayDate = 21;
        const int pconst_grdPayByBankDetailInformation_ColIndex_PayMode = 22;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Payee = 23;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Payee1 = 24;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Remark = 25;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Remark1 = 26;
        const int pconst_grdPayByBankDetailInformation_ColIndex_Createdby = 27;
        const int pconst_grdPayByBankDetailInformation_ColIndex_CreationDate = 28;
        const int pconst_grdPayByBankDetailInformation_ColIndex_ModifyBy = 29;
        const int pconst_grdPayByBankDetailInformation_ColIndex_ModificationDate = 30;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvVoucherno.ErrorMessage = (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvVoucherdate.ErrorMessage = (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PM_ACC_TPayByBank_DataSet"] as DataSet) == null ? null : (Session["PM_ACC_TPayByBank_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPayByBank]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PM_ACC_TPayByBank_DataSet"] as DataSet) == null ? null : (Session["PM_ACC_TPayByBank_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPayByBank]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet_Detail = new DataSet();
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["PayByBankID"] = (Session["PM_ACC_TPayByBank_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["PayByBankID"].ToString();
                ViewState["ModuleReferenceID"] = (Session["PM_ACC_TPayByBank_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["OrganizationUnitID"] = (Session["PM_ACC_TPayByBank_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtVoucherNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpVoucherDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["TransactionDate"].ToString());
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["EntryDate"].ToString());
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                Set_Reversal_Information();

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                {
                    btnGetDetail.Enabled = false;
                }
                else
                {
                    btnGetDetail.Enabled = true;
                }
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PayByBankID"]), false, 0, false);
                Sql_MyDataSet_Detail = (DataSet)Session["PM_ACC_TPayByBank_Detail"];

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows.Count.ToString();
                lblRecord_Top.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows.Count.ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] = null;
                

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);

                ActivateRelatedButtons();
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["PM_ACC_TPayByBank_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtVoucherNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpVoucherDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpReferenceEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text;
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PM_ACC_TPayByBank_DataSet"] = Sql_MyDataSet;
                Set_Reversal_Information();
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                imgbtnOrganizationunit.Visible = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            Set_Value_To_DateTime_Controls();
            Set_Default_OU_Value();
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
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtNumberingTypeDescription.Text = "";
                txtVoucherNo.Text = "";
                hdfVoucherID.Value = "";
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                dtpReferenceEntryDate.SelectedDate = null;
                dtpVoucherDate.SelectedDate = null;

                txtOrganizationUnitCode2.Text = "";
                txtOrganizationUnitDescription2.Text = "";
                hdfOrganizationUnitID2.Value = "";
                cmbPaymentCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtBankCode.Text = "";
                txtBankDescription.Text = "";
                hdfBankID.Value = "";
                txtPayVoucherNoFrom.Text = "";
                hdfRefDocReferenceID.Value = "";
                txtPayVoucherNoTo.Text = "";
                hdfPayVoucherNoToID.Value = "";
                txtPayeeFrom.Text = "";
                txtPayeeTo.Text = "";
                txtVoucherAmountFrom.Text = "";
                txtVoucherAmountTo.Text = "";
                dtpDueDateFrom.SelectedDate = null;
                dtpDueDateTo.SelectedDate = null;

                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                ViewState["AuthorizationBy"] = 0;
                ViewState["AuthorizationDate"] = null;
                ViewState["PayByBankID"] = 0;
                ViewState["ModuleReferenceID"] = 0;
                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                lblVoucherNo.Font.Bold = true;
                rqfvVoucherno.Enabled = true;
                //*** Screen wise changes
                btnGetDetail.Enabled = true;

                ViewState["grdPayByBankDetailInformation_ItemsCount"] = 0;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationunitdescription.Text = "";

                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationunit.Enabled = true;
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvVoucherno.Enabled = false;
                }
                else
                {
                    rqfvVoucherno.Enabled = true;
                }

                cmbNumberingSystem.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] = null;
                

                ViewState["ModuleReferenceID"] = 0;
                ViewState["PayByBankID"] = 0;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PM_ACC_TPayByBank_DataAdapter"] = null;
                Session["PM_ACC_TPayByBank_DataSet"] = null;

                Set_Grid_Value_From_DataSet(0, false, 0, false);

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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

        #endregion

        protected void Set_Focus_To_First_Possible_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);
                }
                else if (dtpVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }

            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);
                }
                else if (dtpVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);
                }
                else if (dtpVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);
                }
                else if (dtpVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtReferenceEntryNumber)
            {
                if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
                int varPayByBankID,
                bool varGetDetail,
                int varRefDocSoftwareSubComponentID,
                bool varFromPageLoad
           )
        {
            try
            {
                if (Search_Detail_Information(varPayByBankID, varGetDetail, varRefDocSoftwareSubComponentID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPayByBankDetailInformation.DataSource = (DataSet)Session["PM_ACC_TPayByBank_Detail"];
                    grdPayByBankDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varPayByBankID,
                bool varGetDetail,
                int varRefDocSoftwareSubComponentID,
                bool varFromPageLoad
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdPayByBankDetailInformation);
                if (varPayByBankID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPayByBankDetailInformation);
                    Session["PM_ACC_TPayByBank_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varPayByBankID == 0 && varFromPageLoad == false && varGetDetail == false)
                {
                    (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Rows.Clear();
                    (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].AcceptChanges();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    DataRow[] dr;
                    dr = (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Select("RefDocSoftwareSubComponentID =" + cmbPaymentCategory.SelectedValue);

                    returnVal = objWS_Account.PM_ACC_TPayByBank_Search_Detail_Information(objLogin_Information.LoginOrganizationUnitID, 0, varPayByBankID, varGetDetail, Convert.ToInt32(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        txtPayeeFrom.Text.Trim(), txtPayeeTo.Text.Trim(), varRefDocSoftwareSubComponentID, txtPayVoucherNoFrom.Text.Trim(), txtPayVoucherNoTo.Text.Trim(), Convert.ToDateTime(dtpDueDateFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDateFrom.SelectedDate), Convert.ToDateTime(dtpDueDateTo.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDateTo.SelectedDate), Convert.ToDecimal(txtVoucherAmountFrom.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVoucherAmountFrom.Text.Trim()), Convert.ToDecimal(txtVoucherAmountTo.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVoucherAmountTo.Text.Trim()), (Session["PM_ACC_TPayByBank_Detail"] == null ? null : (dr.Length == 0 ? null : (varPayByBankID != 0 ? null : (Session["PM_ACC_TPayByBank_Detail"] as DataSet)))), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varGetDetail == true)
                        {
                            (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        }
                        else
                        {
                            Session["PM_ACC_TPayByBank_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TPayByBank_Detail"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                //$$ Check Privileges
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Privileges

                //$$ Reversal date Validation
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    if (dtpReversalDate.SelectedDate == null)
                    {
                        ajxmngr.Alert((Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["PM_ACC_TPayByBank_DataSet"];

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(dtpVoucherDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate) < Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["AuthorizationDate"] == DBNull.Value ? objLogin_Information.ServerDate.Date : Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]))
                    {
                        ajxmngr.Alert((Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                //$$ Reversal date Validation

                //$$ Grid Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPayByBankDetailInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0], pconst_grdPayByBankDetailInformation_BankDetailCode, pconst_grdPayByBankDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPayByBankDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Grid For Sufficient Row

                //$$ Date Validations & Amount Validations***
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {
                    //Date Validations
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpVoucherDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReferenceEntryDate, lblVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(dtpVoucherDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //Date Validations

                    if (objWS_Account.Check_Systemconfiguration_companywise_PaymentReceiptInstrumentExpireInMonth((DateTime)dtpVoucherDate.SelectedDate) == true)
                    {
                        ajxmngr.Alert((Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    for (int i = 0; i < (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        decimal varRefDocBalanceAmount = Convert.ToDecimal((Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Rows[i]["RefDocBalanceAmount"].ToString());
                        decimal varAmount = Convert.ToDecimal((Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0].Rows[i]["Amount"].ToString());

                        if (varAmount > varRefDocBalanceAmount)
                        {
                            ajxmngr.Alert((Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    //Repeated Row Validation
                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[0], pconst_grdPayByBankDetailInformation_BankDetailID, pconst_grdPayByBankDetailInformation_ColIndex_Delete, false, pconst_grdPayByBankDetailInformation_ColIndex_GeneralLedgerAccountID, pconst_grdPayByBankDetailInformation_ColIndex_CurrencyID) == false)
                    //{
                    //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPayByBankDetailInformation);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //Repeated Row Validation

                }
                //$$ Date Validations & Amount Validations***
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                lblVoucherNo.Font.Bold = true;
                lblVoucherNo.Font.Italic = true;
                rqfvVoucherno.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblVoucherNo.Font.Bold = false;
                lblVoucherNo.Font.Italic = false;
                rqfvVoucherno.Enabled = false;
            }
            Set_Focus_To_First_Possible_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode2, txtOrganizationUnitCode2.ID, imgbtnOrganizationUnit2.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, txtVoucherNo, txtVoucherNo.ID, imgbtnVoucherNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBankCode.ID, "", 0, "");
        }
        #endregion

        protected void Set_Attribute_For_PayVoucher_Search()
        {
            if (Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) || Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), txtPayVoucherNoFrom, txtPayVoucherNoFrom.ID, imgbtnPayVoucherNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance), txtPayVoucherNoTo, txtPayVoucherNoTo.ID, imgbtnPayVoucherNoTo.ID, "", 0, "");
            }
            else if (Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), txtPayVoucherNoFrom, txtPayVoucherNoFrom.ID, imgbtnPayVoucherNoFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), txtPayVoucherNoTo, txtPayVoucherNoTo.ID, imgbtnPayVoucherNoTo.ID, "", 0, "");
            }
        }

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpVoucherDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }
        #endregion

        #region Activate_Related_Buttons
        private void ActivateRelatedButtons()
        {
            //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PayByBankID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank + "," + Convert.ToInt32(ViewState["OrganizationUnitID"]) + ")");            
            //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PayByBankID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank + "," + Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) + ")");
        }
        #endregion

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TPayByBank_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdPayByBankDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdPayByBankDetailInformation_ColIndex_BankDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail].Rows.Add(DataSet_Row);

                                Session["PM_ACC_TPayByBank_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdPayByBankDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdPayByBankDetailInformation_Edit] = true;
                                Session["PM_ACC_TPayByBank_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TPayByBank_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPayByBankDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPayByBankDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPayByBankDetailInformation_Delete].ToString()));
                    Session["PM_ACC_TPayByBank_Detail"] = SQL_MyDataSet_Detail_Information;
                }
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
                if (varColumnUniqueName == pconst_grdPayByBankDetailInformation_BankDetailID)
                {
                    ajxmngr.Alert((Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayByBankDetailInformation, varItemIndex, pconst_grdPayByBankDetailInformation_BankDetailID, false);
                }
                if (varColumnUniqueName == pconst_grdPayByBankDetailInformation_Amount)
                {
                    ajxmngr.Alert((Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayByBankDetailInformation, varItemIndex, pconst_grdPayByBankDetailInformation_Amount, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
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
                Sql_MyDataSet = (DataSet)Session["PM_ACC_TPayByBank_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.PM_ACC_TPayByBank_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["PayByBankID"]),
                                                                                Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                                                                Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                                                                txtVoucherNo.Text.Trim(), Convert.ToDateTime(dtpVoucherDate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate),
                                                                                txtRemark.Text, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, (Session["PM_ACC_TPayByBank_Detail"] as DataSet),
                                                                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] as DataSet).Copy()));

                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((Session["PM_ACC_TPayByBank_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                ajxmngr.Alert(ex.Message);
                varError_Number = -1;
               // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();

            int varError_Number = 0;
            string varPayByBankTransactionNumber = "";
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters

                varError_Number = objWS_Account.PM_ACC_TPayByBank_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                                                                txtVoucherNo.Text.Trim(), Convert.ToDateTime(dtpVoucherDate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                                                                varFromAuthorized, (Session["PM_ACC_TPayByBank_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] as DataSet)), out varPayByBankTransactionNumber);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    Clear_Page_Control(true);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varPayByBankTransactionNumber;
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
                ajxmngr.Alert(ex.Message);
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

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, Convert.ToInt32(ViewState["PayByBankID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["PM_ACC_TPayByBank_DataSet"]).Tables[pconstDataSet_Table_TPayByBank].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PayByBank_Reversal, 0, Convert.ToInt32(ViewState["PayByBankID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["PM_ACC_TPayByBank_DataSet"]).Tables[pconstDataSet_Table_TPayByBank].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["PM_ACC_TPayByBank_DataSet"]).Tables[pconstDataSet_Table_TPayByBank].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.PayByBank_PaymentCategory, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void Set_Reversal_Information()
        {
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                pnlReversalInfo.Enabled = true;
            }
            else
            {
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                pnlReversalInfo.Enabled = false;
            }
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank) + ",'" + ViewState["PayByBankID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank) + ",'" + ViewState["PayByBankID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank) + ",'" + ViewState["PayByBankID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank) + ",'" + ViewState["PayByBankID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    }
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank) + ",'" + ViewState["PayByBankID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,'" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank) + ",'" + ViewState["PayByBankID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PM_ACC_TPayByBank_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, hlnkHelp);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                       // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmPayByBank);
                    }

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdPayByBankDetailInformation.Columns[pconst_grdPayByBankDetailInformation_ColIndex_Remark1].Visible = false;
                        grdPayByBankDetailInformation.Columns[pconst_grdPayByBankDetailInformation_ColIndex_Payee1].Visible = false;
                    }
                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["PayByBankID"] = 0;
                    ViewState["ModuleReferenceID"] = 0;
                    ViewState["AuthorizationBy"] = 0;
                    ViewState["AuthorizationDate"] = null;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["grdPayByBankDetailInformation_ItemsCount"] = 0;
                    ViewState["Detail_Info_Changed"] = false;

                    Set_Default_Value_In_Controls();
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Attribute_For_PayVoucher_Search();
                    Set_Validator_Error_Message();
                    
                    Set_Operation_Button();
                    Set_Reversal_Information();
                    ActivateRelatedButtons();

                    //Grid New Code
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Grid_Value_From_DataSet(0, false, 0, true);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #region Operation Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            if (Page.IsValid)
            {
                int varError_Number = 0;

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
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
                                    varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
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
                                Reverse_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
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
                    SearchResult = objWS_Account.PM_ACC_TPayByBank_Search(0, 0, Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), 0, txtVoucherNo.Text.Trim(), objLogin_Information.NullDate,
                                                                                "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.PM_ACC_TPayByBank_Search(0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                                                                txtVoucherNo.Text.Trim(), Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherDate.SelectedDate),
                                                                                txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), txtReversalNumber.Text.Trim(), Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PM_ACC_TPayByBank_DataSet"] = Sql_MyDataSet;
                    Session["PM_ACC_TPayByBank_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_ACC_TPayByBank_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PM_ACC_TPayByBank_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows.Count)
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
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    //int varPayByBankID = 0;

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }
                            break;
                    }
                }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(0, true, Convert.ToInt32(cmbPaymentCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentCategory.SelectedValue), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["PM_ACC_TPayByBank_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((Session["PM_ACC_TPayByBank_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (DataSet)Session["PM_ACC_TPayByBank_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TPayByBank].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet((Session["PM_ACC_TPayByBank_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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

        protected void imgbtnVoucherNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVoucherNo_textChanged(sender, e);
        }

        protected void txtVoucherNo_textChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, txtVoucherNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherNo.ID, out My_DataRow);

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfPayByBankID.Value = My_DataRow["ID"].ToString();
                    txtVoucherNo.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            Set_Focus_To_First_Possible_Control(txtVoucherNo);
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
            }
            else
            {
                Set_Focus_To_First_Possible_Control(txtOrganizationUnitCode);
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingTypeDescription.Text = "";
            }
        }

        protected void imgbtnOrganizationUnit2_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode2_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode2_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode2.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode2.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode2.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrganizationUnitID2.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode2.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitDescription2.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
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

        protected void txtBankCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, true, true, BL_Common.Common.Enum_SituationID.None);

            hdfBankID.Value = My_DataRow["ID"].ToString();
            txtBankCode.Text = My_DataRow["Code"].ToString();
            txtBankDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
            }
        }

        protected void imgbtnPayVoucherNoFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayVoucherNoFrom_TextChanged(sender, e);
        }

        protected void txtPayVoucherNoFrom_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) || Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtPayVoucherNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayVoucherNoFrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt16(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, Convert.ToInt16(cmbPaymentCategory.SelectedValue), txtPayVoucherNoFrom.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);
                hdfRefDocReferenceID.Value = My_DataRow["ID"].ToString();
                txtPayVoucherNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                //txtOrganizationUnitDescription2.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtPayVoucherNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayVoucherNoFrom.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt16(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtPayVoucherNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfRefDocReferenceID.Value = My_DataRow["ID"].ToString();
                txtPayVoucherNoFrom.Text = My_DataRow["Transactionnumber"].ToString();
                //txtOrganizationUnitDescription2.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            if (hdfRefDocReferenceID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoTo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoFrom);
            }
        }

        protected void imgbtnPayVoucherNoTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayVoucherNoTo_TextChanged(sender, e);
        }

        protected void txtPayVoucherNoTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance) || Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDeposit))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, txtPayVoucherNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayVoucherNoTo.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt16(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, Convert.ToInt16(cmbPaymentCategory.SelectedValue), txtPayVoucherNoTo.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);
                hdfPayVoucherNoToID.Value = My_DataRow["ID"].ToString();
                txtPayVoucherNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                //txtOrganizationUnitDescription2.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else if (Convert.ToInt32(cmbPaymentCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtPayVoucherNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayVoucherNoTo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt16(hdfOrganizationUnitID2.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID2.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtPayVoucherNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                hdfPayVoucherNoToID.Value = My_DataRow["ID"].ToString();
                txtPayVoucherNoTo.Text = My_DataRow["Transactionnumber"].ToString();
                //txtOrganizationUnitDescription2.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }

            if (hdfPayVoucherNoToID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherAmountFrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoTo);
            }
        }


        #endregion

        #region  grid information

        protected void grdPayByBankDetailInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPayByBankDetailInformation.DataSource = (DataSet)Session["PM_ACC_TPayByBank_Detail"];
            }
        }

        protected void grdPayByBankDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPayByBankDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPayByBankDetailInformation, (Session["PM_ACC_TPayByBank_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_PM_TPayByBankDetail], pconst_grdPayByBankDetailInformation_Edit, pconst_grdPayByBankDetailInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPayByBank_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtBankDetailCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtBankDetailCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void grdPayByBankDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPayByBankDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPayByBankDetailInformation, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdPayByBankDetailInformation.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                }

                (item[pconst_grdPayByBankDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdPayByBankDetailInformation_Amount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPayByBankDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPayByBankDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                (item[pconst_grdPayByBankDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdPayByBankDetailInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPayByBankDetailInformation_RefDocNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPayByBankDetailInformation_Payee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPayByBankDetailInformation_RefDocAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdPayByBankDetailInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPayByBankDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox), (item[pconst_grdPayByBankDetailInformation_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPayByBankDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox), (item[pconst_grdPayByBankDetailInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPayByBankDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox), (item[pconst_grdPayByBankDetailInformation_Remark].Controls[0] as TextBox));
                }
            }

            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfFixedColumnText1.Value = pconst_grdPayByBankDetailInformation_RefDocNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdPayByBankDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TPayByBank_Detail"];
                    Session["PM_ACC_TPayByBank_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
        }

        protected void grdPayByBankDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPayByBank_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBankDetailCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPayByBankDetailInformation_BankDetailCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPayByBankDetailInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox).TextChanged += new EventHandler(txtBankDetailCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPayByBankDetailInformation_BankDetail.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPayByBankDetailInformation.ID);
                }

                //((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        protected void txtBankDetailCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadNumericTextBox txtBankDetailID = varGridEditableItem[pconst_grdPayByBankDetailInformation_BankDetailID].Controls[0] as RadNumericTextBox;
            RadComboBox cmbCurrencyID = varGridEditableItem[pconst_grdPayByBankDetailInformation_CurrencyID].Controls[0] as RadComboBox;

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPayByBankDetailInformation_BankDetailCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToByte(cmbCurrencyID.SelectedValue), (sender as TextBox).Text.ToString());

            (varGridEditableItem[pconst_grdPayByBankDetailInformation_BankDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

            ViewState["ImageButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdPayByBankDetailInformation_BankDetailID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPayByBankDetailInformation_RefDocNo].Controls[0] as TextBox));
            }
        }
        #endregion

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }

        protected void cmbPaymentCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPayVoucherNoFrom.Text = "";
            txtPayVoucherNoTo.Text = "";
            hdfRefDocReferenceID.Value = "";
            hdfPayVoucherNoToID.Value = "";
            Set_Attribute_For_PayVoucher_Search();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                pnlReversalInfo.Enabled = true;

                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");

                
            }
            else
            {
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                pnlReversalInfo.Enabled = false;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                            {
                                BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank);
                                hdfSoftwareSubComponentID.Value = "";
                                return;
                            }
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                            {
                                if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                                {
                                    switch (Convert.ToInt16(varSearchComponent[1]))
                                    {

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                            {
                                                if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                {
                                                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                                                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                                                    varControlArrayList.Add(hdfOrganizationunitID);
                                                    varControlArrayList.Add(txtOrganizationUnitCode);
                                                    varControlArrayList.Add(txtOrganizationunitdescription);
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfOrganizationunitID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                        {
                                                            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        }
                                                        else
                                                        {
                                                            txtNumberingTypeDescription.Text = "";
                                                        }
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                        cmbNumberingSystem.Items.Clear();
                                                        cmbNumberingSystem.SelectedValue = "";
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                }
                                                else if (varSearchComponent[2].ToString() == txtOrganizationUnitCode2.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfOrganizationUnitID2);
                                                    varControlArrayList.Add(txtOrganizationUnitCode2);
                                                    varControlArrayList.Add(txtOrganizationUnitDescription2);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfOrganizationUnitID2.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode2);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                            {
                                                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfBankID);
                                                    varControlArrayList.Add(txtBankCode);
                                                    varControlArrayList.Add(txtBankDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfBankID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoFrom);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                                    }
                                                }
                                                else if (varSearchComponent_Grid[2] == grdPayByBankDetailInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPayByBank_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPayByBankDetailInformation_BankDetailCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetail].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_Amount].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPayByBankDetailInformation_BankDetailCode].Controls[0] as TextBox));
                                                    }
                                                    Session["grdPayByBank_Row"] = null;
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                                            {
                                                if (varSearchComponent[2].ToString() == txtPayVoucherNoFrom.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfRefDocReferenceID);
                                                    varControlArrayList.Add(txtPayVoucherNoFrom);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                    if (hdfRefDocReferenceID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoTo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoFrom);
                                                    }
                                                }
                                                else if (varSearchComponent[2].ToString() == txtPayVoucherNoTo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfPayVoucherNoToID);
                                                    varControlArrayList.Add(txtPayVoucherNoTo);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                    if (hdfPayVoucherNoToID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherAmountFrom);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoTo);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
                                            {
                                                if (varSearchComponent[2].ToString() == txtPayVoucherNoFrom.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfRefDocReferenceID);
                                                    varControlArrayList.Add(txtPayVoucherNoFrom);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                    if (hdfRefDocReferenceID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoTo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoFrom);
                                                    }
                                                }
                                                else if (varSearchComponent[2].ToString() == txtPayVoucherNoTo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfPayVoucherNoToID);
                                                    varControlArrayList.Add(txtPayVoucherNoTo);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Transaction);

                                                    if (hdfPayVoucherNoToID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherAmountFrom);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayVoucherNoTo);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TPayByBank:
                                            {
                                                if (varSearchComponent[2].ToString() == txtVoucherNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfPayByBankID);
                                                    varControlArrayList.Add(txtVoucherNo);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self);
                                                    if (hdfPayByBankID.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNo);
                                                    }
                                                }
                                            }
                                            break;
                                    }
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                    }
                }
            }
        }


    }
}
