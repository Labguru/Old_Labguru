using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MSupplier_AccountingInformation : System.Web.UI.Page
    {
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Supplier_AccountingInformation = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCompany.ErrorMessage = (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCode.ErrorMessage = (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvReconciliationAccount.ErrorMessage = (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAccountStatementFrequency.ErrorMessage = (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvAccountStatementDuration.ErrorMessage = (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvPaymentBlockReason.ErrorMessage = (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
            if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                if (Convert.ToBoolean((Session["MM_MSupplier_AccountingInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Deactivate"]) == true)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (
                        Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value) == 0
                     && Convert.ToInt32(hdfAuthorizationDescriptionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationDescriptionID.Value) == 0
                     && Convert.ToInt32(hdfToleranceGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToleranceGroupID.Value) == 0
                     && chkIndividualPayment.Checked == false && chkBlockPayment.Checked == false
                    )
                {
                    ajxmngr.Alert((Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReconciliationAccount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (hdfDunningID.Value != "" || hdfDunningID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (txtAccountStatement.Enabled == true && txtAccountStatement.Text == "")
                    {
                        ajxmngr.Alert((Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountStatement);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (txtAccountStatement.Enabled == true && Convert.ToInt32(txtAccountStatement.Text) <= 0)
                    {
                        ajxmngr.Alert((Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountStatement);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //for not selecting vaule even when enabling combo
                    if (cmbDuration.Enabled == true && cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {                
                //BL_Common.Form_Common_Method.Set_Operation_Button(ajxmngr, (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_AccountingInformation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes

                txtCompany.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"]).ToString();
                txtCompanyDesc.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Company"]).ToString();
                hdfCompanyID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CompanyID"]).ToString();
                txtCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["SupplierCode"]).ToString();
                txtDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Supplier"]).ToString();
                hdfCode.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["SupplierID"]).ToString();
                chkDeactivate.Checked = Convert.ToBoolean((Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Deactivate"]));
                txtReconciliationAccount.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"]).ToString();
                txtReconciliationAccountDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"]).ToString();
                hdfGeneralLedgerAccountID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"]).ToString();

                if ((hdfGeneralLedgerAccountID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfGeneralLedgerAccountID.Value != ""))
                {
                    txtReconciliationAccount.ReadOnly = true;
                    imgbtnReconciliationAccount.Enabled = false;
                }
                else
                {
                    txtReconciliationAccount.ReadOnly = false;
                    imgbtnReconciliationAccount.Enabled = true;
                }

                txtAuthorization.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"]).ToString();
                txtAuthorizationDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"]).ToString();
                hdfAuthorizationDescriptionID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"]).ToString();
                txtCashManagementGroup.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CashManagementGroupCode"]).ToString();
                txtCashManagementGroupDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CashManagementGroup"]).ToString();
                hdfCashManagementGroupID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CashManagementGroupID"]).ToString();
                txtReleaseGroup.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ReleaseGroupCode"]).ToString();
                txtReleaseGroupDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ReleaseGroup"]).ToString();
                hdfReleaseGroupID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ReleaseGroupID"]).ToString();
                //*** Screen wise changes

                txtDunningProcedure.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningProcedureCode"].ToString();
                txtDunningDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningProcedure"].ToString();
                hdfDunningID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningProcedureID"].ToString();
                //txtDunningLevel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningLevel"].ToString();
                txtLastDunned.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["LastDunned"].ToString();
                txtAccountStatement.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["StatementFrequency"].ToString();
                cmbDuration.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["StatementFrequencyDurationID"].ToString();

                if (hdfDunningID.Value != "" && hdfDunningID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtAccountStatement.Enabled = true;
                    cmbDuration.Enabled = true;
                    //rqfvAccountStatementDuration.Enabled = true;
                }
                else
                {
                    txtAccountStatement.Enabled = false;
                    cmbDuration.Enabled = false;
                    //rqfvAccountStatementDuration.Enabled = false;
                }

                txtToleranceGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupCode"].ToString();
                txtToleranceGroupDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroup"].ToString();
                hdfToleranceGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupID"].ToString();
                chkIndividualPayment.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["IndividualPayment"]);
                chkBlockPayment.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockPayment"]);
                if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockPayment"]) == true)
                {
                    txtPaymentBlockReasonCode.Enabled = true;
                    imgbtnBlockReason.Enabled = true;
                    lblLatePaymentBlockReason.Font.Bold = true;
                    rqfvPaymentBlockReason.Enabled = true;
                }
                else
                {
                    txtPaymentBlockReasonCode.Enabled = false;
                    imgbtnBlockReason.Enabled = false;
                    lblLatePaymentBlockReason.Font.Bold = false;
                    txtPaymentBlockReasonCode.Text = "";
                    txtLatePaymentBlockReason.Text = "";
                    rqfvPaymentBlockReason.Enabled = false;
                }
                txtLatePaymentBlockReason.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockReasonUserDefinedType"].ToString();
                txtPaymentBlockReasonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockReasonUserDefinedTypeCode"].ToString();
                hdfLatePaymentBlockReason.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockReasonUserDefinedTypeID"].ToString();
                Set_Search_Component_And_Language_Attribute();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                SetControls();
                //txtRecord1.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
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

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_MSupplier_AccountingInformation_DataSet"] == null ? null : (Session["MM_MSupplier_AccountingInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_Supplier_AccountingInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            //int varMoveToRecordCounter;
            //DataSet Sql_MyDataSet = new DataSet();
            //try
            //{
            //    Sql_MyDataSet = (DataSet)Session["MM_MSupplier_AccountingInformation_DataSet"];
            //    //varMoveToRecordCounter = Convert.ToInt32(txtRecord1.Text) - 1;

            //    //$$$ If provided record count information valid.
            //    if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows.Count) && ((varMoveToRecordCounter) >= 0))
            //    {
            //        //ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord1.Text) - 1;
            //        Set_Control_Value_From_DataSet();
            //        Set_Navigate_Button();

            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
            //    }
            //    //$$$ If provided record count information is not valid.
            //    else
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
            //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord1);
            //    }
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            //}
            //finally
            //{
            //    Sql_MyDataSet = null;

            //}
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MSupplier_AccountingInformation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompany.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Company"] = txtCompanyDesc.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? 0 : Convert.ToInt32(hdfCompanyID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Supplier"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfCode.Value == "" ? 0 : Convert.ToInt32(hdfCode.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtReconciliationAccount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtReconciliationAccountDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? 0 : Convert.ToInt32(hdfGeneralLedgerAccountID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"] = txtAuthorization.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"] = txtAuthorizationDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"] = Convert.ToInt32(hdfAuthorizationDescriptionID.Value == "" ? 0 : Convert.ToInt32(hdfAuthorizationDescriptionID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CashManagementGroupCode"] = txtCashManagementGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CashManagementGroup"] = txtCashManagementGroupDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["CashManagementGroupID"] = Convert.ToInt32(hdfCashManagementGroupID.Value == "" ? 0 : Convert.ToInt32(hdfCashManagementGroupID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ReleaseGroupCode"] = txtReleaseGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ReleaseGroup"] = txtReleaseGroupDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["ReleaseGroupID"] = Convert.ToInt32(hdfReleaseGroupID.Value == "" ? 0 : Convert.ToInt32(hdfReleaseGroupID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningProcedureCode"] = txtDunningProcedure.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningProcedure"] = txtDunningDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningProcedureID"] = Convert.ToInt32(hdfDunningID.Value == "" ? 0 : Convert.ToInt32(hdfDunningID.Value));
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["DunningLevel"] = txtDunningLevel.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["LastDunned"] = Convert.ToDateTime(txtLastDunned.Text == "" ? null : txtLastDunned.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["StatementFrequency"] = Convert.ToInt16(txtAccountStatement.Text == "" ? 0 : Convert.ToInt16(txtAccountStatement.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["StatementFrequencyDurationID"] = Convert.ToInt16(cmbDuration.SelectedValue == "" ? 0 : Convert.ToInt16(cmbDuration.SelectedValue));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupCode"] = txtToleranceGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroup"] = txtToleranceGroupDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["PaymentToleranceGroupID"] = Convert.ToInt32(hdfToleranceGroupID.Value == "" ? 0 : Convert.ToInt32(hdfToleranceGroupID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["IndividualPayment"] = chkIndividualPayment.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockPayment"] = chkBlockPayment.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockReasonUserDefinedTypeID"] = Convert.ToInt32(hdfLatePaymentBlockReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLatePaymentBlockReason.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockReasonUserDefinedType"] = txtLatePaymentBlockReason.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["BlockReasonUserDefinedTypeCode"] = txtPaymentBlockReasonCode.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MSupplier_AccountingInformation_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {

            try
            {
                //*** Screen wise changes

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtCompany.Text = "";
                    txtCompanyDesc.Text = "";
                    hdfCompanyID.Value = "";

                    ViewState["SupplierID"] = "";
                    hdfCode.Value = "";
                    txtCode.Text = "";
                    txtDescription.Text = "";
                }
                
                txtReconciliationAccount.Text = "";
                txtReconciliationAccountDescription.Text = "";
                hdfGeneralLedgerAccountID.Value = "";

                if ((hdfGeneralLedgerAccountID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfGeneralLedgerAccountID.Value != ""))
                {
                    txtReconciliationAccount.ReadOnly = true;
                    imgbtnReconciliationAccount.Enabled = false;
                }
                else
                {
                    txtReconciliationAccount.ReadOnly = false;
                    imgbtnReconciliationAccount.Enabled = true;
                }

                txtAuthorization.Text = "";
                txtAuthorizationDescription.Text = "";
                hdfAuthorizationDescriptionID.Value = "";
                txtCashManagementGroup.Text = "";
                txtCashManagementGroupDescription.Text = "";
                hdfCashManagementGroupID.Value = "";
                txtReleaseGroup.Text = "";
                txtReleaseGroupDescription.Text = "";
                hdfReleaseGroupID.Value = "";
                txtLastDunned.Text = "";
                txtDunningProcedure.Text = "";
                txtDunningDescription.Text = "";
                hdfDunningID.Value = "";
                txtLastDunned.Text = "";
                txtDunningLevel.Text = "";
                txtToleranceGroup.Text = "";
                txtToleranceGroupDescription.Text = "";
                hdfToleranceGroupID.Value = "";
                chkIndividualPayment.Checked = false;
                chkBlockPayment.Checked = false;
                txtPaymentBlockReasonCode.Enabled = false;
                imgbtnBlockReason.Enabled = false;
                txtAccountStatement.Enabled = false;
                cmbDuration.Enabled = false;
                lblAccountStatement.Font.Bold = false;
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                //lblRecord.Text = "";
                //txtRecord1.Text = "";
                chkDeactivate.Checked = false;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["MM_MSupplier_AccountingInformationDataAdapter"] = null;
                Session["MM_MSupplier_AccountingInformation_DataSet"] = null;
                SetControls();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
            finally
            {

            }
        }

        #endregion

        protected void SetControls()
        {
            if (hdfDunningID.Value != "" && hdfDunningID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAccountStatement.Enabled = true;
                cmbDuration.Enabled = true;
                //rqfvAccountStatementDuration.Enabled = true;
                rqfvAccountStatementFrequency.Enabled = true;
                lblAccountStatement.Font.Bold = true;
            }
            else
            {
                txtAccountStatement.Enabled = false;
                cmbDuration.Enabled = false;
                txtAccountStatement.Text = "";
                cmbDuration.ClearSelection();
                //rqfvAccountStatementDuration.Enabled = false;
                rqfvAccountStatementFrequency.Enabled = false;
                lblAccountStatement.Font.Bold = false;
            }

            if (chkBlockPayment.Checked == true)
            {
                txtPaymentBlockReasonCode.Enabled = true;
                rqfvPaymentBlockReason.Enabled = true;
                imgbtnBlockReason.Enabled = true;
                lblLatePaymentBlockReason.Font.Bold = true;
                if (hdfLatePaymentBlockReason.Value == "" || hdfLatePaymentBlockReason.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentBlockReasonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else
            {
                txtPaymentBlockReasonCode.Enabled = false;
                txtPaymentBlockReasonCode.Text = "";
                txtLatePaymentBlockReason.Text = "";
                hdfLatePaymentBlockReason.Value = "";
                rqfvPaymentBlockReason.Enabled = false;
                imgbtnBlockReason.Enabled = false;
                lblLatePaymentBlockReason.Font.Bold = false;             
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void Set_Search_Component_And_Language_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompany, txtCompany.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtReconciliationAccount, txtReconciliationAccount.ID, imgbtnReconciliationAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorization, txtAuthorization.ID, imgbtnSearchAuthorization.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashManagementGroup, txtCashManagementGroup, txtCashManagementGroup.ID, imgbtnSearchCashManagementGroup.ID, "", 0, "");
           /// BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_MReleaseGroup, txtReleaseGroup, txtReleaseGroup.ID, imgbtnSearchReleaseGroup.ID, "", 0, "");
           // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MDunningProcedure, txtDunningProcedure, txtDunningProcedure.ID, imgbtnDunningProcedure.ID, "", 0, "");
           // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup, txtToleranceGroup, txtToleranceGroup.ID, imgbtnToleranceGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPaymentBlockReasonCode, txtPaymentBlockReasonCode.ID, imgbtnBlockReason.ID, "", 0, "");
        }

        protected void imgbtnReconciliationAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReconciliationAccount_TextChanged(sender, e);
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompany_TextChanged(sender, e);
        }

        protected void imgbtnSearchAuthorization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAuthorization_TextChanged(sender, e);
        }

        protected void imgbtnSearchCashManagementGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCashManagementGroup_TextChanged(sender, e);
        }

        protected void imgbtnSearchReleaseGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReleaseGroup_TextChanged(sender, e);
        }

        protected void imgbtnDunningProcedure_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDunningProcedure_TextChanged(sender, e);
        }

        protected void imgbtnToleranceGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtToleranceGroup_TextChanged(sender, e);
        }

        protected void imgbtnBlockReason_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPaymentBlockReason_TextChanged(sender, e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Fill_Combo();
                ViewState["SupplierID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);
                hdfCode.Value = Request.QueryString["ModuleID"];
                txtCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                txtDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompany.Text = objLogin_Information.LoginCompanyCode;
                txtCompanyDesc.Text = objLogin_Information.LoginCompany;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_AccountingInformation);
                    Session["MM_MSupplier_AccountingInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_AccountingInformation, hlnkHelp);
                //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMSupplier_AccountInformation);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMSupplier_AccountInformation, 5056, 2, "Ar", "Metacube", "Common_i18N");

                    Set_Validator_Error_Message();
                    txtPaymentBlockReasonCode.Enabled = false;
                    imgbtnBlockReason.Enabled = false;
                    lblLatePaymentBlockReason.Font.Bold = false;
                    txtAccountStatement.Enabled = false;
                    cmbDuration.Enabled = false;
                    lblAccountStatement.Font.Bold = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    Set_Search_Component_And_Language_Attribute();
                    Set_Operation_Button();
                    btnSearch_Click(sender, e);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
                    //*** Screen wise changes set focus on first control of page.
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid == true)
            {

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    try
                    {

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["MM_MSupplier_AccountingInformation_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MSupplier_AccountingInformation_Update(Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value),
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), chkDeactivate.Checked,
                            Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                            Convert.ToInt32(hdfAuthorizationDescriptionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationDescriptionID.Value),
                            Convert.ToInt32(hdfCashManagementGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashManagementGroupID.Value),
                            Convert.ToInt32(hdfReleaseGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReleaseGroupID.Value),
                            Convert.ToInt32(hdfDunningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDunningID.Value),
                            Convert.ToInt16(txtAccountStatement.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAccountStatement.Text),
                            Convert.ToByte(cmbDuration.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDuration.SelectedValue.ToString()),
                            Convert.ToInt32(hdfToleranceGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToleranceGroupID.Value), Convert.ToBoolean(chkIndividualPayment.Checked),
                            Convert.ToBoolean(chkBlockPayment.Checked), Convert.ToInt32(hdfLatePaymentBlockReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLatePaymentBlockReason.Value));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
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
                                else
                                {
                                   
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                               
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters

                            varError_Number = objWS_MaterialManagement.MM_MSupplier_AccountingInformation_Insert(Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value),
                             Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), chkDeactivate.Checked, Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                             Convert.ToInt32(hdfAuthorizationDescriptionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationDescriptionID.Value),
                             Convert.ToInt32(hdfCashManagementGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashManagementGroupID.Value), Convert.ToInt32(hdfReleaseGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReleaseGroupID.Value), Convert.ToInt32(hdfDunningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDunningID.Value), Convert.ToInt16(txtAccountStatement.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDunningID.Value),
                             Convert.ToByte(cmbDuration.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDuration.SelectedValue),
                             Convert.ToInt32(hdfToleranceGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfToleranceGroupID.Value),
                             chkIndividualPayment.Checked, chkBlockPayment.Checked, Convert.ToInt32(hdfLatePaymentBlockReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLatePaymentBlockReason.Value));
                            // varSupplierID, varCompanyID,                                                                varGeneralLedgerAccountID, varAuthorizationGroupID,             varCashManagementGroupID,                varReleaseGroupID,     varInterestIndicatorID,             varFrequency,                                                                                                                                   varDurationID,                                                                                                          varCreatedbyID, varModifyByID
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Search_1(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value));
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
                            }
                        }
                    }
                    catch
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;

                    }
                }
            }
            //else
            //    Page.Validate("Saving_Validation");
            //    SetControls();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (hdfCode.Value != "")
            {
                Search_1(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value));// to be asked hdfGeneralLedgerAccountID.Value == "" ? 0 : Convert.ToInt32(hdfGeneralLedgerAccountID.Value));
            }
        }

        protected void Search_1(int varCompanyID, int varSupplierID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
               
                    SearchResult = objWS_MaterialManagement.MM_MSupplier_AccountingInformation_Search(varSupplierID, varCompanyID, out Sql_MyDataSet, out SQL_MyDataAdapter);
                
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_MSupplier_AccountingInformation_DataSet"] = Sql_MyDataSet;
                    Session["MM_MSupplier_AccountingInformationDataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    Clear_Page_Control();
                    SetControls();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
                SetControls();
                SQL_MyDataAdapter = null;
            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //    int varError_Number = 0;
            //    DataSet Sql_MyDataSet = new DataSet();
            //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        try
            //        {
            //            Sql_MyDataSet = (DataSet)Session["MM_MSupplier_AccountingInformation_DataSet"];


            //            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //            int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows.Count;

            //            int varDeletedSupplierID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows[pvarDataSet_RowCounter]["SupplierID"];

            //            //$$$ If delete from dataset is successful
            //            if (Delete_From_DataSet(Sql_MyDataSet))
            //            {
            //                //*** Screen wise changes for parameter
            //                varError_Number = objWS_MaterialManagement.MM_MSupplier_AccountingInformation_Delete(varDeletedSupplierID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value));

            //                //$$$ If delete from database is successful
            //                if (varError_Number == 0)
            //                {
            //                    Sql_MyDataSet.AcceptChanges();
            //                    Session["MM_MSupplier_AccountingInformation_DataSet"] = Sql_MyDataSet;

            //                    //$$$ If only one record was present and that was deleted suceessfully.
            //                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                    {
            //                        Clear_Page_Control();
            //                        Set_Operation_Button();
            //                    }
            //                    else
            //                    {
            //                        //$$$ If last record was deleted and that was deleted suceessfully.
            //                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                        {
            //                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                        }
            //                        Set_Control_Value_From_DataSet();
            //                        Set_Navigate_Button();
            //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                    }
            //                }
            //                //$$$ If delete from database is not successful
            //                else
            //                {
            //                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                    }
            //                    else
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                    }
            //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
            //                }
            //            }
            //            //$$$ If delete from dataset is not successful
            //            else
            //            {
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //                Sql_MyDataSet.RejectChanges();
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
            //            }
            //        }
            //        catch
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //            Sql_MyDataSet.RejectChanges();
            //            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
            //        }
            //        finally
            //        {
            //            objWS_MaterialManagement = null;
            //            Sql_MyDataSet = null;
            //            SetControls();

            //        }
            //    }
            //}
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control(true);
            Set_Operation_Button();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                
                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MSupplier_AccountingInformationDataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MSupplier_AccountingInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_AccountingInformation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        ViewState["ScreenInEditMode"] = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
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
                    SetControls();
                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                hdfCode.Value = Request.QueryString["ModuleID"];
                txtCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                txtDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompany.Text = objLogin_Information.LoginCompanyCode;
                txtCompanyDesc.Text = objLogin_Information.LoginCompany;
                Set_Operation_Button();
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Correspondence_Account_Info, objLogin_Information.LoginLanguageID, true);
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
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_AccountingInformation);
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
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCode);
                                                    varControlArrayList.Add(txtCode);
                                                    varControlArrayList.Add(txtDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfCompanyID.Value != "" && hdfCode.Value != "")
                                                    {
                                                        Search_1(Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value));
                                                        if (hdfCode.Value == "" || hdfCode.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Clear_Page_Control();
                                                        ViewState["ScreenInEditMode"] = false;
                                                        Set_Operation_Button();
                                                    }

                                                    if ((txtCode.Text != ""))
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReconciliationAccount);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCompany.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCompanyID);
                                                    varControlArrayList.Add(txtCompany);
                                                    varControlArrayList.Add(txtCompanyDesc);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfCompanyID.Value != "" && hdfCode.Value != "")
                                                    {
                                                        Search_1(Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfCode.Value));
                                                    }
                                                    else
                                                    {
                                                        Clear_Page_Control();
                                                        ViewState["ScreenInEditMode"] = false;
                                                        Set_Operation_Button();
                                                    }
                                                    if (hdfCompanyID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
                                                    }
                                                }

                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                            {
                                                if (varSearchComponent[2].ToString() == txtReconciliationAccount.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                    varControlArrayList.Add(txtReconciliationAccount);
                                                    varControlArrayList.Add(txtReconciliationAccountDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfGeneralLedgerAccountID.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorization);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReconciliationAccount);
                                                    }
                                                }

                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup:
                                            {
                                                if (varSearchComponent[2].ToString() == txtAuthorization.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfAuthorizationDescriptionID);
                                                    varControlArrayList.Add(txtAuthorization);
                                                    varControlArrayList.Add(txtAuthorizationDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfAuthorizationDescriptionID.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToleranceGroup);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorization);
                                                    }
                                                }

                                            }
                                            break;

                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashManagementGroup:
                                        //    {
                                        //        if (varSearchComponent[2].ToString() == txtCashManagementGroup.ID.ToString())
                                        //        {
                                        //            varControlArrayList.Add(hdfCashManagementGroupID);
                                        //            varControlArrayList.Add(txtCashManagementGroup);
                                        //            varControlArrayList.Add(txtCashManagementGroupDescription);

                                        //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        //            if (hdfCashManagementGroupID.Value != "")
                                        //            {
                                        //                ViewState["Search_From_TextChange"] = true;
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseGroup);
                                        //            }
                                        //            else
                                        //            {
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashManagementGroup);
                                        //            }
                                        //        }

                                        //    }
                                        //    break;

                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_MReleaseGroup:
                                        //    {
                                        //        if (varSearchComponent[2].ToString() == txtReleaseGroup.ID.ToString())
                                        //        {
                                        //            varControlArrayList.Add(hdfReleaseGroupID);
                                        //            varControlArrayList.Add(txtReleaseGroup);
                                        //            varControlArrayList.Add(txtReleaseGroupDescription);

                                        //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //            if (hdfReleaseGroupID.Value != "")
                                        //            {
                                        //                ViewState["Search_From_TextChange"] = true;
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDunningProcedure);
                                        //            }
                                        //            else
                                        //            {
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseGroup);
                                        //            }
                                        //        }

                                        //    }
                                        //    break;

                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MDunningProcedure:
                                        //    {
                                        //        if (varSearchComponent[2].ToString() == txtDunningProcedure.ID.ToString())
                                        //        {
                                        //            varControlArrayList.Add(hdfDunningID);
                                        //            varControlArrayList.Add(txtDunningProcedure);
                                        //            varControlArrayList.Add(txtDunningDescription);

                                        //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //            if (hdfDunningID.Value != "")
                                        //            {
                                        //                ViewState["Search_From_TextChange"] = true;
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountStatement);
                                        //            }
                                        //            else
                                        //            {
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDunningProcedure);
                                        //            }
                                        //        }

                                        //    }
                                        //    break;

                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup:
                                        //    {
                                        //        if (varSearchComponent[2].ToString() == txtToleranceGroup.ID.ToString())
                                        //        {
                                        //            varControlArrayList.Add(hdfToleranceGroupID);
                                        //            varControlArrayList.Add(txtToleranceGroup);
                                        //            varControlArrayList.Add(txtToleranceGroupDescription);

                                        //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //            if (hdfToleranceGroupID.Value != "")
                                        //            {
                                        //                ViewState["Search_From_TextChange"] = true;
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIndividualPayment);
                                        //            }
                                        //            else
                                        //            {
                                        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToleranceGroup);
                                        //            }
                                        //        }

                                        //    }
                                        //    break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                            {
                                                if (varSearchComponent[2].ToString() == txtPaymentBlockReasonCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfLatePaymentBlockReason);
                                                    varControlArrayList.Add(txtPaymentBlockReasonCode);
                                                    varControlArrayList.Add(txtLatePaymentBlockReason);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfLatePaymentBlockReason.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentBlockReasonCode);
                                                    }
                                                }

                                            }
                                            SetControls();
                                            break;
                                    }
                                    Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                    hdfSoftwareSubComponentID.Value = "";
                                }
                            }
                            break;
                    }
                }
            }
            
        }

        #region text changed

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompany.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompany.ID, out My_DataRow, 0, 0, txtCompany.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyDesc.Text = My_DataRow["Description"].ToString();
            txtCompany.Text = My_DataRow["Code"].ToString();

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)!=0
                && Convert.ToInt32(hdfCode.Value == ""?BL_Common.Common.Const_Zero_Value_In_String_DataType :hdfCode.Value)!=0)
            {
                Search_1(Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfCode.Value));
            }
            else
            {
                Clear_Page_Control();
                ViewState["ScreenInEditMode"] = false;
                Set_Operation_Button();
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow; 
            DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            hdfCode.Value = My_DataRow["ID"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            ViewState["SupplierID"] = My_DataRow["ID"].ToString();            
            if (hdfCompanyID.Value != "" && ViewState["SupplierID"].ToString() != "")
            {
                Search_1(Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(ViewState["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierID"]));
                if (hdfCode.Value == "" || hdfCode.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            else
            {
                Clear_Page_Control();
                ViewState["ScreenInEditMode"] = false;
                Set_Operation_Button();
            }
            if (hdfCode.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReconciliationAccount);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtReconciliationAccount_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information;
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtReconciliationAccount.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReconciliationAccount.ID, out My_DataRow, objLogin_Information.LoginCompanyID, txtReconciliationAccount.Text, objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Supplier_Payable_Account), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account), 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            //hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            //txtReconciliationAccountDescription.Text = My_DataRow["Description"].ToString();
            //txtReconciliationAccount.Text = My_DataRow["Code"].ToString();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfGeneralLedgerAccountID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReconciliationAccount);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorization);
            //}
        }

        protected void txtAuthorization_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorization.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAuthorization.ID, out My_DataRow);
            //hdfAuthorizationDescriptionID.Value = My_DataRow["ID"].ToString();
            //txtAuthorizationDescription.Text = My_DataRow["Description"].ToString();
            //txtAuthorization.Text = My_DataRow["Code"].ToString();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfAuthorizationDescriptionID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorization);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToleranceGroup);
            //}
        }

        protected void txtCashManagementGroup_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashManagementGroup, txtCashManagementGroup.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCashManagementGroup.ID, out My_DataRow);
            //hdfCashManagementGroupID.Value = My_DataRow["ID"].ToString();
            //txtCashManagementGroupDescription.Text = My_DataRow["Description"].ToString();
            //txtCashManagementGroup.Text = My_DataRow["Code"].ToString();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfCashManagementGroupID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashManagementGroup);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseGroup);
            //}
        }

        protected void txtReleaseGroup_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_MReleaseGroup, txtReleaseGroup.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReleaseGroup.ID, out My_DataRow);
            //hdfReleaseGroupID.Value = My_DataRow["ID"].ToString();
            //txtReleaseGroupDescription.Text = My_DataRow["Description"].ToString();
            //txtReleaseGroup.Text = My_DataRow["Code"].ToString();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfReleaseGroupID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseGroup);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDunningProcedure);
            //}

        }

        protected void txtDunningProcedure_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MDunningProcedure, txtDunningProcedure.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDunningProcedure.ID, out My_DataRow);
            //hdfDunningID.Value = My_DataRow["ID"].ToString();
            //txtDunningDescription.Text = My_DataRow["Description"].ToString();
            //txtDunningProcedure.Text = My_DataRow["Code"].ToString();
            //txtLastDunned.Text = My_DataRow["LastDunned"].ToString();
            //txtDunningLevel.Text = My_DataRow["DunningLevel"].ToString();
            //SetControls();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfDunningID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDunningProcedure);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountStatement);
            //}
        }

        protected void txtToleranceGroup_TextChanged(object sender, EventArgs e)
        {

            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup, txtToleranceGroup.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtToleranceGroup.ID, out My_DataRow);
            //hdfToleranceGroupID.Value = My_DataRow["ID"].ToString();
            //txtToleranceGroupDescription.Text = My_DataRow["Description"].ToString();
            //txtToleranceGroup.Text = My_DataRow["Code"].ToString();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfToleranceGroupID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToleranceGroup);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIndividualPayment);
            //}
        }

        protected void txtPaymentBlockReason_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //DentaSoft.Search.Quick_Search_1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPaymentBlockReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaymentBlockReasonCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_AccountingInfo_LatePaymentBlockReason, txtPaymentBlockReasonCode.Text, false, false, BL_Common.Common.Enum_SituationID.None);
            //hdfLatePaymentBlockReason.Value = My_DataRow["ID"].ToString();
            //txtLatePaymentBlockReason.Text = My_DataRow["Description"].ToString();
            //txtPaymentBlockReasonCode.Text = My_DataRow["Code"].ToString();
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfLatePaymentBlockReason.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentBlockReasonCode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
        }

        #endregion

        protected void chkBlockPayment_CheckedChanged(object sender, EventArgs e)
        {
            SetControls();
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}

