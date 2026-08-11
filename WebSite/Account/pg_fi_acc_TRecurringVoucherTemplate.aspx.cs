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
    public partial class pg_fi_acc_TRecurringVoucherTemplate : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MRecurringVoucherTemplate = 0;

        const byte pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;

        int pvarDataSet_RowCounter;

        const string pconst_grdJournalVoucherRecurringDetailInformation_Edit = "Edit";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Delete = "Delete";
        const string pconst_grdJournalVoucherRecurringDetailInformation_RecurringVoucherDetailID = "RecurringVoucherDetailID";
        const string pconst_grdJournalVoucherRecurringDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJournalVoucherRecurringDetailInformation_RecurringVoucherID = "RecurringVoucherID";
        const string pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode#";
        const string pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdJournalVoucherRecurringDetailInformation_AllowOtherCurrency = "AllowOtherCurrency";
        const string pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID = "DebitCreditID#";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Debit = "Debit";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Credit = "Credit";
        const string pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit = "DebitCreditID";
        const string pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Amount = "Amount#";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Amt = "Amount";
        const string pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount = "BaseAmount";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Remark = "Remark";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Remark1 = "Remark1";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Hidden_Amount = "Hidden_Amount";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Hidden_BaseAmount = "Hidden_BaseAmount";
        const string pconst_grdJournalVoucherRecurringDetailInformation_Createdby = "Createdby";
        const string pconst_grdJournalVoucherRecurringDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdJournalVoucherRecurringDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJournalVoucherRecurringDetailInformation_ModificationDate = "ModificationDate";

        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_RecurringVoucherDetailID = 2;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_RecurringVoucherID = 4;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_GeneralLedgerAccountID = 5;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_GeneralLedgerAccountCode = 6;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_GeneralLedgerAccount = 7;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_AllowOtherCurrency = 8;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_DebitCreditID = 9;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_ExchangeRate = 11;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Amount = 12;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_BaseAmount = 13;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Remark = 14;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Remark1 = 15;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Hidden_Amount = 16;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Hidden_BaseAmount = 17;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Createdby = 18;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_CreationDate = 19;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_ModifyBy = 20;
        const int pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_ModificationDate = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTemplateNo.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvTemplateDescription.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvPostingFrequency.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNumberingSystemforRecurringVouchers.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEffectiveFrom.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvEffectiveTo.ErrorMessage = (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] as DataSet) == null ? null : (Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] as DataSet).Tables[pconstDataSet_Table_MRecurringVoucherTemplate]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Detail = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MRecurringVoucherTemplate_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["RecurringVoucherID"] = (Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] as DataSet).Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["RecurringVoucherID"].ToString();
                ViewState["ModuleReferenceID"] = (Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] as DataSet).Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystemforRecurringVouchers.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemforRecurringVouchers, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);

                txtTemplateNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["TemplateNo"].ToString();
                txtTemplateDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["TemplateDescription"].ToString();
                cmbPostingFrequency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["DurationID"].ToString();
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystemforRecurringVouchers.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["RecuVoucNumberingsystemID"].ToString();

                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                dtpEffectiveFrom.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"].ToString());

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"].ToString() == objLogin_Information.NullDate.ToString())
                {
                    dtpEffectiveFrom.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveFrom.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);
                }

                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveTo"]).ToString() == objLogin_Information.NullDate.ToString())
                {
                    dtpEffectiveTo.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveTo.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
                }
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["RecurringVoucherID"]), false);
                Sql_MyDataSet_Detail = (DataSet)Session["FI_ACC_TRecurringVoucher_Detail"];
                if (Sql_MyDataSet_Detail.Tables[0].Rows.Count > 0)
                {
                    decimal varCreditSum = 0, varDebitSum = 0;
                    for (int i = 0; i < Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows.Count; i++)
                    {
                        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows[i][pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                        {
                            varCreditSum = varCreditSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows[i][pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount]);
                        }
                        if (Convert.ToByte(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows[i][pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                        {
                            varDebitSum = varDebitSum + Convert.ToDecimal(Sql_MyDataSet_Detail.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows[i][pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount]);
                        }
                    }
                    txtDebitBaseamount.Text = varDebitSum.ToString();
                    txtCreditbaseamount.Text = varCreditSum.ToString();
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] = null;
                

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
            bool vvarControlArrayListeturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MRecurringVoucherTemplate_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["TemplateNo"] = txtTemplateNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["TemplateDescription"] = txtTemplateDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["RecuVoucNumberingsystemID"] = cmbNumberingSystemforRecurringVouchers.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["DurationID"] = cmbPostingFrequency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                }

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveTo"] == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = objLogin_Information.NullDate;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = dtpEffectiveTo.SelectedDate;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                vvarControlArrayListeturnVal = false;
                objLogin_Information = null;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return vvarControlArrayListeturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool vvarControlArrayListeturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                vvarControlArrayListeturnVal = false;
            }
            return vvarControlArrayListeturnVal;
        }

        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpEffectiveFrom.SelectedDate = objLogin_Information.ServerDate;
            dtpEffectiveTo.SelectedDate = objLogin_Information.ServerDate;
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
                imgbtnOrganizationunit.Enabled = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnitDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemforRecurringVouchers, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnitDescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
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
                ViewState["RecurringVoucherID"] = 0;
                ViewState["ModuleReferenceID"] = 0;
                //$$$ If code generation setting is automatic.
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["Detail_Info_Changed"] = false;
                lblTemplateNo.Font.Bold = true;
                rqfvTemplateNo.Enabled = true;
                //*** Screen wise changes

                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingTypeDescription.Text = "";
                hdfRecurringVoucherID.Value = "";
                txtTemplateNo.Text = "";
                txtTemplateDescription.Text = "";

                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveTo.SelectedDate = null;
                cmbPostingFrequency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRemark.Text = "";
                txtTemplateDescription.Text = "";
                txtDebitBaseamount.Text = "";
                txtCreditbaseamount.Text = "";

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvTemplateNo.Enabled = false;
                }
                else
                {
                    rqfvTemplateNo.Enabled = true;
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] = null;
                

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitDescription.Text = "";

                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystemforRecurringVouchers.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationunit.Enabled = true;
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbNumberingSystem.SelectedValue = Convert.ToString(ViewState["DefaultNumberingSystemValue"]);
                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                }

                cmbNumberingSystem.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_Acc_MRecurringVoucherTemplate_DataAdapter"] = null;
                Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] = null;

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["RecurringVoucherID"]), false);

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                   //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varRecurringVoucherDetailID,
                int varReferenceID,
                int varRecurringVoucherID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdJournalVoucherRecurringDetailInformation);
                if (varRecurringVoucherID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJournalVoucherRecurringDetailInformation);
                    Session["FI_ACC_TRecurringVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_TRecurringVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varRecurringVoucherID == 0 && varFromClearScreen == false)
                {
                    (Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_TRecurringVoucher_Detail_Original"] = (Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_TRecurringVoucherTemplate_Search_Detail_Information(varRecurringVoucherDetailID, varReferenceID, varRecurringVoucherID);

                    Session["FI_ACC_TRecurringVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_TRecurringVoucher_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session[""];

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdJournalVoucherRecurringDetailInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0], pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode, pconst_grdJournalVoucherRecurringDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherRecurringDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdJournalVoucherRecurringDetailInformation, (Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_GeneralLedgerAccountID, pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_CurrencyID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJournalVoucherRecurringDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                int varReturnValue = 0;
                varReturnValue = objWS_Account.FI_ACC_TRecurringVoucherTemplate_SavingValidations(Convert.ToInt32(hdfOrganizationunitID.Value));

                //$$ Organization Unit Deactivate validation ***
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                        {
                            ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                       // break; 

                }
                //$$ Organization Unit Deactivate validation ***


                //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***
                if (grdJournalVoucherRecurringDetailInformation.Items.Count > 0)
                {
                    for (int i = 0; i < grdJournalVoucherRecurringDetailInformation.Items.Count; i++)
                    {
                        if (Convert.ToBoolean((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[i]["Delete"]) == false)
                        {
                            varReturnValue = objWS_Account.FI_ACC_TRecurringVoucherTemplate_SavingValidations_Detail(Convert.ToInt32((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0].Rows[i]["GeneralLedgerAccountID"]), objLogin_Information.LoginCompanyID, Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToByte((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0].Rows[i]["CurrencyID"]), Convert.ToDecimal((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0].Rows[i]["ExchangeRate"]));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                                    {
                                        ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, i, pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                   // break;
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                                    {
                                        ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, i, pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                            }

                        }
                    }
                }
                //$$ GeneralLedgerAccount Deactivate, Tolerence Limit & Tolerence Percentage Validation ***

                decimal vatDebit = 0;
                decimal varCredit = 0;
                decimal varTotalDebitCredit = 0;
                vatDebit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit, pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount, pconst_grdJournalVoucherRecurringDetailInformation_Delete, false));
                varCredit = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit((Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit, pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount, pconst_grdJournalVoucherRecurringDetailInformation_Delete, false));
                varTotalDebitCredit = vatDebit - varCredit;

                if (varTotalDebitCredit != 0)
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (dtpEffectiveFrom.SelectedDate <= objLogin_Information.LoginFinYearStartingDate || dtpEffectiveFrom.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToDateTime(dtpEffectiveTo.SelectedDate) < Convert.ToDateTime(dtpEffectiveFrom.SelectedDate))
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate), Convert.ToInt32(ViewState["RecurringVoucherID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] = SQL_MyDataSet_MultiLanguage_Information;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
                //objWS_Logistic = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varRecurringVoucherDetailID,
               int varReferenceID,
               int varRecurringVoucherID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varRecurringVoucherDetailID, varReferenceID, varRecurringVoucherID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJournalVoucherRecurringDetailInformation.DataSource = (DataSet)Session["FI_ACC_TRecurringVoucher_Detail"];
                    grdJournalVoucherRecurringDetailInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Value_From_Component_Search

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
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
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate);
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
                                                {
                                                    if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                    {
                                                        varControlArrayList.Add(hdfOrganizationunitID);
                                                        varControlArrayList.Add(txtOrganizationUnitCode);
                                                        varControlArrayList.Add(txtOrganizationUnitDescription);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (hdfOrganizationunitID.Value != "")
                                                        {
                                                            ViewState["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                            ViewState["OrganizationUnit"] = txtOrganizationUnitDescription.Text;
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemforRecurringVouchers, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);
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
                                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                            cmbNumberingSystem.Items.Clear();
                                                            cmbNumberingSystem.SelectedValue = "";
                                                            txtNumberingTypeDescription.Text = "";
                                                        }
                                                    }
                                                }
                                                break;
                                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate:
                                                {
                                                    if (varSearchComponent[2].ToString() == txtTemplateNo.ID.ToString())
                                                    {
                                                        varControlArrayList.Add(hdfRecurringVoucherID);
                                                        varControlArrayList.Add(txtTemplateNo);
                                                        varControlArrayList.Add(txtTemplateDescription);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        if (hdfRecurringVoucherID.Value != "")
                                                        {
                                                            ViewState["Search_From_TextChange"] = true;
                                                            btnSearch_Click(sender, e);
                                                        }
                                                        else
                                                        {
                                                            Set_Focus_To_Next_Control(txtTemplateNo);
                                                        }
                                                    }
                                                }
                                                break;
                                            case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJournalVoucherRecurringDetailInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecurringVoucher_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate);
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                                                            }

                                                            if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                                            }
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            if (((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                                ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate);
                                                            }
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                        Session["grdRecurringVoucher_Row"] = null;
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
                lblTemplateNo.Font.Bold = true;
                lblTemplateNo.Font.Italic = true;
                rqfvTemplateNo.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblTemplateNo.Font.Bold = false;
                lblTemplateNo.Font.Italic = false;
                rqfvTemplateNo.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, txtTemplateNo, txtTemplateNo.ID, imgbtnTemplateNo.ID, "", 0, "");
        }

        //Grid New Code

        #region Update_Single_Row_In_Dataset

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TRecurringVoucher_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdJournalVoucherRecurringDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdJournalVoucherRecurringDetailInformation_RecurringVoucherDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows.Add(DataSet_Row);

                                Session["FI_ACC_TRecurringVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJournalVoucherRecurringDetailInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdJournalVoucherRecurringDetailInformation_Edit] = true;
                                Session["FI_ACC_TRecurringVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJournalVoucherRecurringDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_TRecurringVoucher_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherRecurringDetailInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherRecurringDetailInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJournalVoucherRecurringDetailInformation_Delete].ToString()));
                    Session["FI_ACC_TRecurringVoucher_Detail"] = SQL_MyDataSet_Detail_Information;
                }

                txtDebitBaseamount.Text = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit, pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount, pconst_grdJournalVoucherRecurringDetailInformation_Delete, false)).ToString();
                txtCreditbaseamount.Text = (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdJournalVoucherRecurringDetailInformation_DebitCredit, pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount, pconst_grdJournalVoucherRecurringDetailInformation_Delete, false)).ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, varItemIndex, pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID)
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, varItemIndex, pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID)
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, varItemIndex, pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherRecurringDetailInformation_Amount)
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, varItemIndex, pconst_grdJournalVoucherRecurringDetailInformation_Amount, false);
                }
                if (varColumnUniqueName == pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate)
                {
                    ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdJournalVoucherRecurringDetailInformation, varItemIndex, pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
        }
        #endregion

        protected void Set_Focus_To_Next_Control(object sender)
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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTemplateNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateNo);
                }
                else if (txtTemplateDescription.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateDescription);
                }
                else if (cmbPostingFrequency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPostingFrequency);
                }
                else if (cmbNumberingSystemforRecurringVouchers.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystemforRecurringVouchers);
                }
                else if (dtpEffectiveFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                }
                else if (dtpEffectiveTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtTemplateNo)
            {
                if (txtTemplateNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateNo);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTemplateNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateNo);
                }
                else if (txtTemplateDescription.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateDescription);
                }
                else if (cmbPostingFrequency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPostingFrequency);
                }
                else if (cmbNumberingSystemforRecurringVouchers.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystemforRecurringVouchers);
                }
                else if (dtpEffectiveFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                }
                else if (dtpEffectiveTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == cmbPostingFrequency)
            {
                if (txtTemplateDescription.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTemplateDescription);
                }
                else if (cmbPostingFrequency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPostingFrequency);
                }
                else if (cmbNumberingSystemforRecurringVouchers.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystemforRecurringVouchers);
                }
                else if (dtpEffectiveFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                }
                else if (dtpEffectiveTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate) + ",'" + ViewState["RecurringVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate) + ",'" + ViewState["RecurringVoucherID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, hlnkHelp);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                          //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMRecurringVoucherTemplate);
                    }

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdJournalVoucherRecurringDetailInformation.Columns[pconst_grdJournalVoucherRecurringDetailInformation_ColIndex_Remark1].Visible = false;
                    }

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["RecurringVoucherID"] = 0;
                    ViewState["ModuleReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Detail_Info_Changed"] = false;

                    Set_Default_Value_In_Controls();
                    ViewState["DefaultNumberingSystemValue"] = cmbNumberingSystem.SelectedValue;
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    
                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["RecurringVoucherID"]), true);
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Operation_Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    objWS_Account = new WS_DentaSoft.WS_Account();

                    string vvarControlArrayListecurringVoucherNo;
                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_Acc_MRecurringVoucherTemplate_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_TRecurringVoucherTemplate_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["RecurringVoucherID"]),
                                                                                                    Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["ReferenceID"]), txtTemplateNo.Text.Trim(),
                                                                                                    txtTemplateDescription.Text.Trim(), Convert.ToByte(cmbPostingFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPostingFrequency.SelectedValue), Convert.ToInt32(cmbNumberingSystemforRecurringVouchers.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemforRecurringVouchers.SelectedValue),
                                                                                                    Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), txtRemark.Text, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                                                                                    (Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] as DataSet).Copy()));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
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
                                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_TRecurringVoucherTemplate_Insert(Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtTemplateNo.Text.Trim(), txtTemplateDescription.Text.Trim(),
                                                                                                    Convert.ToByte(cmbPostingFrequency.SelectedValue), Convert.ToInt32(cmbNumberingSystemforRecurringVouchers.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemforRecurringVouchers.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                                                                                                    Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                                                                                                    txtRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate)] as DataSet).Copy()), out vvarControlArrayListecurringVoucherNo);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + vvarControlArrayListecurringVoucherNo;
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
                                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                }
                                else
                                {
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
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Account = null;
                        objLogin_Information = null;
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
                    SearchResult = objWS_Account.FI_ACC_TRecurringVoucherTemplate_Search(0, 0, 0, txtTemplateNo.Text.Trim(), txtTemplateDescription.Text.Trim(), 0, 0, objLogin_Information.NullDate,
                                                                                            objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                else
                {
                    SearchResult = objWS_Account.FI_ACC_TRecurringVoucherTemplate_Search(0, Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), txtTemplateNo.Text.Trim(),
                                                                                            txtTemplateDescription.Text.Trim(), Convert.ToByte(cmbPostingFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPostingFrequency.SelectedValue),
                                                                                            Convert.ToInt32(cmbNumberingSystemforRecurringVouchers.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystemforRecurringVouchers.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                                                                                            txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);

                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] = Sql_MyDataSet;
                    Session["FI_Acc_MRecurringVoucherTemplate_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
                objLogin_Information = null;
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_Acc_MRecurringVoucherTemplate_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows.Count;

                    int varDeletedRecurringVoucherID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows[pvarDataSet_RowCounter]["RecurringVoucherID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_ACC_TRecurringVoucherTemplate_Delete(varDeletedRecurringVoucherID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] = Sql_MyDataSet;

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
                            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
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
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                    objLogin_Information = null;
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_Acc_MRecurringVoucherTemplate_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_Acc_MRecurringVoucherTemplate_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control(true);
                dtpEffectiveFrom.SelectedDate = DateTime.Now.Date;
                Set_Operation_Button();
            }
        }

        #endregion

        #region Nevigation_Button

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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MRecurringVoucherTemplate_DataSet"];

                varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MRecurringVoucherTemplate].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }
        #endregion

        #region Component_Search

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

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystemforRecurringVouchers, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, false);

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
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingTypeDescription.Text = "";
            }
        }

        protected void imgbtnTemplateNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTemplateNo_TextChanged(sender, e);
        }

        protected void txtTemplateNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, txtTemplateNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTemplateNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, txtTemplateNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);

                if (My_DataRow["ID"].ToString() != "")
                {
                    hdfRecurringVoucherID.Value = My_DataRow["ID"].ToString();
                    txtTemplateNo.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        #endregion

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPostingFrequency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TRecurringVoucherTemplate, objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required
        }

        protected void grdJournalVoucherRecurringDetailInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJournalVoucherRecurringDetailInformation.DataSource = (DataSet)Session["FI_ACC_TRecurringVoucher_Detail"];
            }
        }

        protected void grdJournalVoucherRecurringDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJournalVoucherRecurringDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJournalVoucherRecurringDetailInformation, (Session["FI_ACC_TRecurringVoucher_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_aa_MRecurringVoucherTemplatedetail], pconst_grdJournalVoucherRecurringDetailInformation_Edit, pconst_grdJournalVoucherRecurringDetailInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, objLogin_Information.LoginLanguageID, true);
        }

        protected void grdJournalVoucherRecurringDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJournalVoucherRecurringDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (grdJournalVoucherRecurringDetailInformation.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                }

                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;
                (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;

                (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";

                if (Convert.ToInt32((item[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }

                if ((item[pconst_grdJournalVoucherRecurringDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                {
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherRecurringDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdJournalVoucherRecurringDetailInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJournalVoucherRecurringDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdJournalVoucherRecurringDetailInformation_Remark].Controls[0] as TextBox));
                }
            }

            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfItemCommandLabelName.Value = pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        protected void grdJournalVoucherRecurringDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_ACC_TRecurringVoucher_Detail"] = null;
                Session["FI_ACC_TRecurringVoucher_Detail"] = (Session["FI_ACC_TRecurringVoucher_Detail_Original"] as DataSet).Copy();
                ViewState["TRecurringVoucher_Detail_SerialNo"] = 0;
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
                    if (hdfOrganizationunitID.Value == "")
                    {
                        ajxmngr.Alert((Session["FI_Acc_MRecurringVoucherTemplate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdJournalVoucherRecurringDetailInformation, true) == false)
                        {
                            e.Canceled = true;
                        }
                    }
                }
            }
        }

        protected void grdJournalVoucherRecurringDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdRecurringVoucher_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJournalVoucherRecurringDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ID = pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(CalculateAmount);

                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(CalculateAmount);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Check_Currency);
                //sudhir
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(
                    BL_Common.Common.Enum_Operators.Multiply.ToString(),
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox),
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox),
                    (item[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as TextBox));//, null, null, (item[pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount].Controls[0] as TextBox), null);

            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            txtExchangeRate.Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                txtExchangeRate.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(objLogin_Information.ServerDate.Date, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
        }

        protected void Check_Currency(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadTextBox txtRemark = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Remark].Controls[0] as RadTextBox;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
        }

        protected void DebitCredit(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox;

            //txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text)).ToString();

            //if (txtAmount.Text != "")
            //{
            //    if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
            //    {
            //        (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
            //        (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
            //    }
            //    else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
            //    {
            //        (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
            //        (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
            //    }
            //}
            if ((varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox);
            }
            else if ((varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox);
            }
        }

        protected void CalculateAmount(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmbDebitCredit = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            RadTextBox txtRemark = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Remark].Controls[0] as RadTextBox;
            RadTextBox txtRemark1 = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Remark1].Controls[0] as RadTextBox;

            txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();

            if (txtAmount.Text != "")
            {
                if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                {
                    (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (-1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (-1)).ToString();
                }
                else if (Convert.ToByte(cmbDebitCredit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                {
                    (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAmount.Text) * (1)).ToString();
                    (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtBaseAmt.Text) * (1)).ToString();
                }
            }
            if ((sender as RadNumericTextBox).ID == pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate.ToString())
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Amount].Controls[0] as RadNumericTextBox);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_Remark].Controls[0] as TextBox);
            }
        }

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            RadComboBox cmbDebitCreditID = varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_DebitCreditID].Controls[0] as RadComboBox;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
            (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? false : My_DataRow["AllowOtherCurrency"]);
            (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = My_DataRow["ExchangeRate"].ToString();

            if (Convert.ToByte((varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate));
                (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_ExchangeRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
            }

            if ((varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
            }
            if (((varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDebitCreditID);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdRecurringVoucher_Row"];
                    txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJournalVoucherRecurringDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }
    }
}
