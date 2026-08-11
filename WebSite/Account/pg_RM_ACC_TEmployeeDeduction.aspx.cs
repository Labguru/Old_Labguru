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
    public partial class pg_RM_ACC_TEmployeeDeduction : System.Web.UI.Page
    {
        #region Varibles_Declaration

        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";

        const byte pconstDataSet_Table_RM_ACC_TEmployeeDeduction = 0;

        #endregion

        #region Set_Validator_Error_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnitCode.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEmployeeDeductionNumber.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDeductionDate.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEmployeeCode.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvEmployeeDeductionAccountDefinationCode.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvOpeningAmount.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();
                rqfvReceiptAmount.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvNumberOfInstallments.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvReceiptRoute.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvBankCash.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvReceiptMode.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvProcessReversalDate.ErrorMessage = (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["RM_ACC_TEmployeeDeduction_DataSet"] == null ? null : (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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

                ViewState["EmployeeDeductionID"] = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionID"].ToString();
                ViewState["ReferenceID"] = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                cmbStatus.SelectedValue = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                hdfOrganizationUnitID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_System_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    cmbNumberingSystem.SelectedValue = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                    txtNumberingSystem.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                }
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;

                txtEmployeeDeductionNumber.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                //DtpDeductionDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToShortDateString());
                DtpDeductionDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
             //   Set_Calendar_Property(DtpDeductionDate, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                //DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                DtpEntryDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EntryDate"]);
               // Set_Calendar_Property(DtpEntryDate, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfEmployeeID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployee.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Employee"].ToString();

                hdfEmployeeDeductionAccountDefinationID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionAccountDefinationID"].ToString();
                txtEmployeeDeductionAccountDefinationCode.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionAccountDefinationCode"].ToString();
                txtEmployeeDeductionAccountDefination.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionAccountDefination"].ToString();

                hdfEmployeeEarningAccountDefinationID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningAccountDefinationID"].ToString();

                if (Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value) != 0)
                {
                    lblEmployeeEarningNumber.Font.Bold = true;
                    rqfvEmployeeEarningNumber.Enabled = true;
                    txtEmployeeEarningNumber.ReadOnly = false;
                    imgbtnEmployeeEarningNumber.Enabled = true;
                }
                else
                {
                    lblEmployeeEarningNumber.Font.Bold = false;
                    rqfvEmployeeEarningNumber.Enabled = false;
                    txtEmployeeEarningNumber.ReadOnly = true;
                    imgbtnEmployeeEarningNumber.Enabled = false;
                }

                hdfEmployeeEarningID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningID"].ToString();
                hdfEmployeeEarningReferenceID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningReferenceID"].ToString();
                txtEmployeeEarningNumber.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningTransactionNumber"].ToString();

                if (((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningTransactionDate"]) == DBNull.Value)
                {
                    txtEmployeeEarningDate.Text = "";
                }
                else
                {
                    txtEmployeeEarningDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningTransactionDate"]).ToShortDateString());
                }

                txtEarningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningAmount"].ToString());
                txtEarningBalanceAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningBalanceAmount"].ToString());

                txtReversalNumber.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();
                
                if (((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    DTPReversalDate.SelectedDate = null;
                }
                else
                {
                    //DTPReversalDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                    DTPReversalDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(DTPReversalDate, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtProcessedReversalNumber.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionNumber"].ToString();

                if (((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]) == DBNull.Value)
                {
                    DtpProcessedReversalDate.SelectedDate = null;
                }
                else
                {
                    //DtpProcessedReversalDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]).ToShortDateString());
                    DtpProcessedReversalDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]);
                   // Set_Calendar_Property(DtpProcessedReversalDate, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]));
                }
                txtOpeningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OpeningAmount"].ToString());
                txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["DeductionAmount"].ToString());
                txtNumberOfInstallments.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NumberOfInstallment"].ToString());
                txtInstallmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstallmentAmount"].ToString());
                txtBalanceAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BalanceAmount"].ToString());
                cmbReceiptRoute.SelectedValue = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();

                Set_Receipt_Route_And_Mode();
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    hdfBankID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                    txtBankCashCode.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                    txtBankCash.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                }
                else
                {
                    hdfCashID.Value = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                    txtBankCashCode.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                    txtBankCash.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                }
                cmbReceiptMode.SelectedValue = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                txtBankCharges.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankCharges"].ToString());
                txtNetReceipt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NetReceipt"].ToString());

                if (((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReceiptDueDate"]) == DBNull.Value)
                {
                    DTPReceiptDueDate.SelectedDate = null;
                }
                else
                {
                    //DTPReceiptDueDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReceiptDueDate"]).ToShortDateString());
                    DTPReceiptDueDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReceiptDueDate"]);
                   // Set_Calendar_Property(DTPReceiptDueDate, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReceiptDueDate"]));
                }
                ActivateRelatedButtons();
                Reversal_Information_Related();
                Set_Instrument_Related_Controls();

                txtInstrumentNumber.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();

                if (((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentDate"]) == DBNull.Value)
                {
                    DTPInstrumentDate.SelectedDate = null;
                }
                else
                {
                  //  DTPInstrumentDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentDate"]).ToShortDateString());
                    DTPInstrumentDate.SelectedDate=Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                   // Set_Calendar_Property(DTPInstrumentDate, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }

                if (((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDate"]) == DBNull.Value)
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }
                if (txtBankDate.SelectedDate != null)
                {
                    DtpEntryDate.Enabled = false;
                }
                else
                {
                    DtpEntryDate.Enabled = true;
                }
                txtRemark.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalRemark.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                txtProcessedReversalRemark.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalRemark"].ToString();
                //*** Screen wise changes
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] = null;

                lblCreatedBy.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                lblProcessedReversedBy.Text = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversedBy"].ToString();
                lblProcessedReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows.Count.ToString());

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToInt32(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text.Trim();

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtEmployeeDeductionNumber.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["TransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString());

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString());

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeID"] = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployee.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionAccountDefinationID"] = Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionAccountDefinationCode"] = txtEmployeeDeductionAccountDefinationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeDeductionAccountDefination"] = txtEmployeeDeductionAccountDefination.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningAccountDefinationID"] = Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningID"] = Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningReferenceID"] = Convert.ToInt32(hdfEmployeeEarningReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningReferenceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningTransactionNumber"] = txtEmployeeEarningNumber.Text;

                if (txtEmployeeEarningDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEmployeeEarningDate.Text);
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["EmployeeEarningBalanceAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtEarningBalanceAmount.Text);

                if (DTPReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionNumber"] = txtProcessedReversalNumber.Text.Trim();
                if (DtpProcessedReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["OpeningAmount"] = Convert.ToDecimal(txtOpeningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOpeningAmount.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["DeductionAmount"] = Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NumberOfInstallment"] = Convert.ToByte(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstallmentAmount"] = Convert.ToDecimal(txtInstallmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstallmentAmount.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BalanceAmount"] = Convert.ToDecimal(txtBalanceAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBalanceAmount.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = Convert.ToByte(cmbReceiptRoute.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCashCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBankCash.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CashDetailID"] = Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtBankCashCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtBankCash.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = Convert.ToByte(cmbReceiptMode.SelectedValue);
                if (DTPReceiptDueDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReceiptDueDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReceiptDueDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReceiptDueDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                if (DTPInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPInstrumentDate.SelectedDate.ToString());
                }

                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankCharges"] = txtBankCharges.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankCharges"] = Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text));
                //Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NetReceipt"] = txtNetReceipt.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["NetReceipt"] = Convert.ToDecimal(txtNetReceipt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetReceipt.Text));

                //if (txtBankDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["BankDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.Text);
                //}
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[pvarDataSet_RowCounter]["ProcessedReversalRemark"] = txtProcessedReversalRemark.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["RM_ACC_TEmployeeDeduction_DataSet"] = Sql_MyDataSet;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                ViewState["ScreenInEditMode"] = false;

                ViewState["EmployeeDeductionID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                ViewState["ScreenInEditMode"] = false;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOUCalendarStartingDate.Value = "";

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;

                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                ViewState["AutomaticNumberingSystem"] = false;
                lblEmployeeDeductionNumber.Font.Bold = true;
                lblEmployeeDeductionNumber.Font.Italic = true;
                rqfvEmployeeDeductionNumber.Enabled = true;

                cmbNumberingSystem.Enabled = true;

                txtEmployeeDeductionNumber.Text = "";
                DtpDeductionDate.SelectedDate =null;
                //Set_Calendar_Property(DtpDeductionDate, objLogin_Information.ServerDate);
                txtReferenceEntryNumber.Text = "";
                DtpEntryDate.SelectedDate = null;
               // Set_Calendar_Property(DtpEntryDate, objLogin_Information.ServerDate);
                txtOpeningAmount.Text = "";

                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";

                hdfEmployeeDeductionAccountDefinationID.Value = "";
                txtEmployeeDeductionAccountDefinationCode.Text = "";
                txtEmployeeDeductionAccountDefination.Text = "";
                DtpEntryDate.Enabled = true;
                hdfEmployeeEarningAccountDefinationID.Value = "";

                if (Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value) != 0)
                {
                    lblEmployeeEarningNumber.Font.Bold = true;
                    rqfvEmployeeEarningNumber.Enabled = true;
                    txtEmployeeEarningNumber.ReadOnly = false;
                    imgbtnEmployeeEarningNumber.Enabled = true;
                }
                else
                {
                    lblEmployeeEarningNumber.Font.Bold = false;
                    rqfvEmployeeEarningNumber.Enabled = false;
                    txtEmployeeEarningNumber.ReadOnly = true;
                    imgbtnEmployeeEarningNumber.Enabled = false;
                }

                txtEmployeeEarningNumber.Text = "";
                hdfEmployeeEarningID.Value = "";
                hdfEmployeeEarningReferenceID.Value = "";
                txtEmployeeEarningDate.Text = "";
                txtEarningAmount.Text = "";
                txtEarningBalanceAmount.Text = "";
                
                txtReversalNumber.Text = "";
                DTPReversalDate.SelectedDate = null;
                txtProcessedReversalNumber.Text = "";
                DtpProcessedReversalDate.SelectedDate= null;
              //  Set_Calendar_Property(DTPReversalDate, objLogin_Information.ServerDate);
               // Set_Calendar_Property(DtpProcessedReversalDate, objLogin_Information.ServerDate);
                txtDeductionAmount.Text = "";
                txtNumberOfInstallments.Text = "";
                txtInstallmentAmount.Text = "";
                txtBalanceAmount.Text = "";

                cmbReceiptRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Set_Receipt_Route_And_Mode();

                hdfBankID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCash.Text = "";

                hdfCashID.Value = "";

                cmbReceiptMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                DTPReceiptDueDate.SelectedDate = null;
                //Set_Calendar_Property(DTPReceiptDueDate, objLogin_Information.ServerDate);
                Reversal_Information_Related();
                Set_Instrument_Related_Controls();

                txtInstrumentNumber.Text = "";
                DTPInstrumentDate.SelectedDate = null;

                //txtBankDate.Text = "";
                txtBankDate.SelectedDate = null;
                txtRemark.Text = "";
                txtReversalRemark.Text = "";
                txtProcessedReversalRemark.Text = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";
                lblProcessedReversedBy.Text = "";
                lblProcessedReversedDate.Text = "";

                txtRecord.Text = "";
                lblRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    Set_Controls_As_Per_Login_Type();
                }
                ActivateRelatedButtons();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                Session["RM_ACC_TEmployeeDeduction_DataAdapter"] = null;
                Session["RM_ACC_TEmployeeDeduction_DataSet"] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                
                if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] = SQL_MyDataSet_MultiLanguage_Information;

                if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(txtOpeningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOpeningAmount.Text)) == 0)
                {
                    ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(txtOpeningAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOpeningAmount.Text)) > Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)))
                {
                    ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblDeductionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpDeductionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblDeductionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (DTPReceiptDueDate.SelectedDate != null && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReceiptDueDate.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())).Date))
                {
                    ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPReceiptDueDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (DTPInstrumentDate.SelectedDate != null && (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPInstrumentDate.SelectedDate.ToString())).Date != Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())).Date))
                {
                    ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ DebitCredit Validation
                // if session null then it will search the data and then validate                    
                if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] == null)
                {
                    WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);

                    if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] != null)
                {
                    if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet).Tables[0.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    byte varReturnValue = 0;
                    varReturnValue = objWS_Account.RM_ACC_TEmployeeDeduction_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value),
                    objLogin_Information.LoginFinancialYearID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
                    Convert.ToByte(cmbReceiptRoute.SelectedValue), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value),
                    Convert.ToInt32(hdfEmployeeEarningReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningReferenceID.Value), 
                    Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)),
                    Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())),
                    Convert.ToDecimal(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)),
                    Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }

                if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))
                {
                    byte varReturnValue = 0;
                    varReturnValue = objWS_Account.RM_ACC_TEmployeeDeduction_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value),
                    objLogin_Information.LoginFinancialYearID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process),
                    Convert.ToByte(cmbReceiptRoute.SelectedValue), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value),
                    Convert.ToInt32(hdfEmployeeEarningReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningReferenceID.Value), 
                    Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)),
                    Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())),
                    Convert.ToDecimal(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)),
                    Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                            {
                                //ajxmngr.Alert((Session["PM_ACC_TEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }

                if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblDeductionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (Convert.ToDateTime(DTPReversalDate.SelectedDate== "" ? objLogin_Information.NullDate : DTPReversalDate.SelectedDate).Date < Convert.ToDateTime(DtpDeductionDate.SelectedDate).Date)
                    //{
                    //    ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_EntryDate_TransactionDate_Compare]["Description"].ToString() + " " + lblDeductionDate.Text);
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPReversalDate);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (Convert.ToDateTime(DTPReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString()))).Date > objLogin_Information.ServerDate.Date)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(DTPReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    byte varReturnValue = 0;
                    varReturnValue = objWS_Account.RM_ACC_TEmployeeDeduction_SavingValidations(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value),
                    objLogin_Information.LoginFinancialYearID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse),
                    Convert.ToByte(cmbReceiptRoute.SelectedValue), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value),
                    Convert.ToInt32(hdfEmployeeEarningReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningReferenceID.Value), 
                    Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)),
                    Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())),
                    Convert.ToDecimal(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)),
                    Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Bank]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                            {
                                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                }

                if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
                {
                    if (Convert.ToDateTime(DtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString()))).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString())).Date)
                    {
                        ajxmngr.Alert(lblProcessedReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_EntryDate_TransactionDate_Compare]["Description"].ToString() + " " + lblDeductionDate.Text);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessedReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToDateTime(DtpProcessedReversalDate.SelectedDate == null? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString()))).Date > objLogin_Information.ServerDate.Date)
                    {
                        ajxmngr.Alert(lblProcessedReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessedReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(DtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblProcessedReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessedReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varReturnValue = 0;
                    //varReturnValue = objWS_Account.RM_ACC_TEmployeeDeduction_SavingValidations_Reverse(Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]));

                    switch (varReturnValue)
                    {

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        #endregion

        #region Set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtEmployeeDeductionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionNumber);
                }
                else if (DtpDeductionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpDeductionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtEmployeeDeductionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionNumber);
                }
                else if (DtpDeductionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpDeductionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtEmployeeDeductionNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtEmployeeDeductionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionNumber);
                }
                else if (DtpDeductionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpDeductionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == DtpDeductionDate)
            {
                if (DtpDeductionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpDeductionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == DtpEntryDate)
            {
                if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtEmployeeCode)
            {
                if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null&& DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtEmployeeDeductionAccountDefinationCode)
            {
                if (txtEmployeeDeductionAccountDefinationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionAccountDefinationCode);
                }
                else if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtEmployeeEarningNumber)
            {
                if (txtEmployeeEarningNumber.Text == "" && txtEmployeeEarningNumber.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeEarningNumber);
                }
                else if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtDeductionAmount)
            {
                if (Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                }
                else if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtNumberOfInstallments)
            {
                if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberOfInstallments);
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == cmbReceiptRoute)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == txtBankCashCode)
            {
                if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
            else if (sender == cmbReceiptMode)
            {
                if (Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (DTPInstrumentDate.SelectedDate == null && DTPInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DTPInstrumentDate);
                }
            }
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_System_Defined()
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

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblEmployeeDeductionNumber.Font.Bold = true;
                lblEmployeeDeductionNumber.Font.Italic = true;
                rqfvEmployeeDeductionNumber.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblEmployeeDeductionNumber.Font.Bold = true;
                lblEmployeeDeductionNumber.Font.Italic = true;
                rqfvEmployeeDeductionNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblEmployeeDeductionNumber.Font.Bold = false;
                lblEmployeeDeductionNumber.Font.Italic = false;
                rqfvEmployeeDeductionNumber.Enabled = false;
            }

            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        #endregion

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           // DtpDeductionDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
          DtpDeductionDate.SelectedDate=  BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
           // DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //DTPReceiptDueDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            DTPReceiptDueDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
          //  Set_Calendar_Property(DtpDeductionDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
           // Set_Calendar_Property(DtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(DTPReceiptDueDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbReceiptRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            txtNumberOfInstallments.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_One_Value_In_String_DataType);

            Set_Receipt_Route_And_Mode();
            Reversal_Information_Related();
            Set_Instrument_Related_Controls();
            Set_Installment_Amount();
            Set_Value_To_DateTime_Controls();
        }

        private void Set_Installment_Amount()
        {
            if (Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)) != 0)
            {
                txtInstallmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) / Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)))));
                Set_Focus_To_Next_Control(cmbReceiptRoute);
            }
        }

        private void Set_Receipt_Route_And_Mode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbReceiptMode.Items.Clear();
            if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }

            if (cmbReceiptRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (cmbReceiptRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else
            {
                txtBankCashCode.Attributes.Remove("onkeydown");
            }

            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                cmbReceiptMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reversal_Information_Related();
            Set_Instrument_Related_Controls();
            Set_Focus_To_Next_Control(cmbStatus);
        }

        private void Reversal_Information_Related()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReverseInformation.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReverseInformation.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
                {
                    pnlProcessedReverseInformation.Enabled = true;
                    lblProcessedReversalDate.Font.Bold = true;

                    rqfvProcessReversalDate.Enabled = true;
                }
                else
                {
                    pnlProcessedReverseInformation.Enabled = false;
                    lblProcessedReversalDate.Font.Bold = false;

                    rqfvProcessReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReverseInformation.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
                pnlProcessedReverseInformation.Enabled = true;
                lblProcessedReversalDate.Font.Bold = false;

                rqfvProcessReversalDate.Enabled = false;
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        protected void Set_Controls_As_Per_Login_Type()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                hdfOUCalendarStartingDate.Value = Convert.ToString(objLogin_Information.LoginOUCalenderStartingDate);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_System_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }

                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, txtEmployeeDeductionNumber, txtEmployeeDeductionNumber.ID, imgbtnEmployeeDeductionNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, txtEmployeeDeductionAccountDefinationCode, txtEmployeeDeductionAccountDefinationCode.ID, imgbtnEmployeeDeductionAccountDefinationCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning, txtEmployeeEarningNumber, txtEmployeeEarningNumber.ID, imgbtnEmployeeEarningNumber.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtProcessedReversalNumber, txtProcessedReversalNumber.ID, imgbtnProcessedReversal.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction_ProcessReversal);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction_Reversal);
            
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction);


        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["EmployeeDeductionID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion


        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreen_InitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreen_InitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] = SQL_MyScreen_InitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreen_InitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTEmployeeDeduction);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["EmployeeDeductionID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Controls_As_Per_Login_Type();
                   
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    if (Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value) != 0)
                    {
                        lblEmployeeEarningNumber.Font.Bold = true;
                        rqfvEmployeeEarningNumber.Enabled = true;
                        txtEmployeeEarningNumber.ReadOnly = false;
                        imgbtnEmployeeEarningNumber.Enabled = true;
                    }
                    else
                    {
                        lblEmployeeEarningNumber.Font.Bold = false;
                        rqfvEmployeeEarningNumber.Enabled = false;
                        txtEmployeeEarningNumber.ReadOnly = true;
                        imgbtnEmployeeEarningNumber.Enabled = false;
                    }
                    ActivateRelatedButtons();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtEmployeeDeductionNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #endregion

        #region Text Changed Events

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeDeductionNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, txtEmployeeDeductionNumber.Text.Trim(), true, true, txtEmployeeDeductionNumber.ID, out My_DataRow);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtEmployeeDeductionNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionNumber);
            }
        }

        protected void imgbtnEmployeeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeDeductionAccountDefinationCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeDeductionAccountDefinationCode_TextChanged(sender, e);
        }

        protected void imgbtnEmployeeEarning_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeEarning_TextChanged(sender, e);
        }

        protected void imgbtnBankCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashCode_TextChanged(sender, e);
        }

        protected void imgbtnProcessedReversal_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessedReversalNumber_TextChanged(sender, e);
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
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Reverse, txtReversalNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Ten);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
            
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfReversalID.Value = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                txtEmployeeDeductionNumber.Text = "";
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(sender as Control);
            }
            ViewState["ImageButtonClicked"] = false;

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
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    Set_Numbering_System_ViewState();
                //}
                //else
                //{
                //    cmbNumberingSystem.Items.Clear();
                //   // txtNumberingTypeDescription.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                // txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }  
            //DataRow My_DataRow;
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            //hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            //txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            //txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            //ViewState["ImageButtonClicked"] = false;

            //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            //    if (Numbering_System_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //        Set_Numbering_System_ViewState();
            //    }
            //    else
            //    {
            //        cmbNumberingSystem.Items.Clear();
            //        txtNumberingSystem.Text = "";
            //        Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            //    }
            //}
            //else
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    lblEmployeeDeductionNumber.Font.Bold = true;
            //    lblEmployeeDeductionNumber.Font.Italic = true;
            //    rqfvEmployeeDeductionNumber.Enabled = true;
            //    cmbNumberingSystem.Items.Clear();
            //    txtNumberingSystem.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //}
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value) != 0)
            {
                hdfEmployeeEarningID.Value = "";
                hdfEmployeeEarningReferenceID.Value = "";
                txtEmployeeEarningNumber.Text = "";
                txtEmployeeEarningDate.Text = "";
                txtEarningAmount.Text = "";
                txtEarningBalanceAmount.Text = "";

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtEmployeeEarningNumber.ID, (sender as Control).ID, true);
            }

            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtEmployeeCode);
        }

        protected void txtEmployeeDeductionAccountDefinationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, txtEmployeeDeductionAccountDefinationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeDeductionAccountDefinationCode.ID, out My_DataRow);
            hdfEmployeeDeductionAccountDefinationID.Value = My_DataRow["ID"].ToString();
            txtEmployeeDeductionAccountDefinationCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDeductionAccountDefination.Text = My_DataRow["Description"].ToString();
            hdfEmployeeEarningAccountDefinationID.Value = My_DataRow["EmployeeEarningAccountDefinationID"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value) != 0)
            {
                hdfEmployeeEarningID.Value = "";
                hdfEmployeeEarningReferenceID.Value = "";
                txtEmployeeEarningNumber.Text = "";
                txtEmployeeEarningDate.Text = "";
                txtEarningAmount.Text = "";
                txtEarningBalanceAmount.Text = "";

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtEmployeeEarningNumber.ID, (sender as Control).ID, true);
            }
            if (Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value) != 0)
            {
                lblEmployeeEarningNumber.Font.Bold = true;
                rqfvEmployeeEarningNumber.Enabled = true;
                txtEmployeeEarningNumber.ReadOnly = false;
                imgbtnEmployeeEarningNumber.Enabled = true;
            }
            else
            {
                lblEmployeeEarningNumber.Font.Bold = false;
                rqfvEmployeeEarningNumber.Enabled = false;
                txtEmployeeEarningNumber.ReadOnly = true;
                imgbtnEmployeeEarningNumber.Enabled = false;
            }

            Set_Focus_To_Next_Control(txtEmployeeDeductionAccountDefinationCode);
        }

        protected void txtEmployeeEarning_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning, txtEmployeeEarningNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeEarningNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"]), 0, txtEmployeeEarningNumber.Text.Trim(), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            hdfEmployeeEarningID.Value = My_DataRow["ID"].ToString();
            hdfEmployeeEarningReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtEmployeeEarningNumber.Text = My_DataRow["Transactionnumber"].ToString();
            if (My_DataRow["Transactiondate"].ToString() != "")
            {
                txtEmployeeEarningDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["Transactiondate"]).ToShortDateString());
            }
            else
            {
                txtEmployeeEarningDate.Text = "";
            }
            txtEarningAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["EarningAmount"].ToString());
            txtEarningBalanceAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["BalanceAmount"].ToString());
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtEmployeeEarningNumber);
        }

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCash.Text = My_DataRow["Description"].ToString();
                }
                else
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCash.Text = My_DataRow["Description"].ToString();
                }
                Set_Focus_To_Next_Control(txtBankCashCode);
            }
            else
            {
                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtProcessedReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, txtProcessedReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessedReversalNumber.ID, out My_DataRow);
            txtProcessedReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessedReversalNumber);
            }
        }

        #endregion

        #region Navigation Button Events

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varEmployeeDeductionNumber = "";
            int varEmployeeDeductionID = 0;
            int varEmployeeDeductionReferenceID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.RM_ACC_TEmployeeDeduction_Insert(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            txtEmployeeDeductionNumber.Text.Trim(), Convert.ToDateTime(DtpDeductionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                            Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value),
                            txtReversalNumber.Text.Trim(),txtProcessedReversalNumber.Text.Trim(),
                            Convert.ToDecimal(txtOpeningAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOpeningAmount.Text.Trim())),
                            Convert.ToDecimal(txtDeductionAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text.Trim())),
                            Convert.ToByte(txtNumberOfInstallments.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text.Trim())),
                            Convert.ToDecimal(txtInstallmentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstallmentAmount.Text.Trim())),
                            Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value),
                            Convert.ToInt32(hdfEmployeeEarningReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningReferenceID.Value),
                            Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                            Convert.ToDateTime(DTPReceiptDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReceiptDueDate.SelectedDate.ToString()))),
                            txtInstrumentNumber.Text.Trim(),
                            Convert.ToDateTime(DTPInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPInstrumentDate.SelectedDate.ToString()))),
                            Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                            txtRemark.Text.Trim(), "", "", (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet).Copy()),
                            out varEmployeeDeductionNumber, out varEmployeeDeductionID, out varEmployeeDeductionReferenceID);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["EmployeeDeductionNo"] = varEmployeeDeductionNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                else
                {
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

        private int Update_Record(bool varFromAuthorized, bool varFromProcessed, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.RM_ACC_TEmployeeDeduction_Update(
                        Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtEmployeeDeductionNumber.Text,
                        Convert.ToDateTime(DtpDeductionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value),
                        Convert.ToDecimal(txtOpeningAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOpeningAmount.Text.Trim())),
                        Convert.ToDecimal(txtDeductionAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text.Trim())),
                        Convert.ToByte(txtNumberOfInstallments.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text.Trim())),
                        Convert.ToDecimal(txtInstallmentAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInstallmentAmount.Text.Trim())),
                        Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value),
                        Convert.ToInt32(hdfEmployeeEarningReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningReferenceID.Value),
                        Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                        Convert.ToDateTime(DTPReceiptDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReceiptDueDate.SelectedDate.ToString()))),
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(DTPInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPInstrumentDate.SelectedDate.ToString()))),
                        Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text)),
                        txtRemark.Text.Trim(),
                        (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, varFromProcessed,
                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet).Copy()),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    if (varFromProcessed)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                ajxmngr.Alert(ex.Message);
                
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, Convert.ToInt32(ViewState["EmployeeDeductionID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction_Reversal, 0, Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(DTPReversalDate.SelectedDate== null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString() + varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString());
                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblEmployeeDeductionNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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

        #region Reverse_Processed_Record

        protected void Reverse_Processed_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0,(short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction_ProcessReversal, 0, Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(DtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString()))), txtProcessedReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Process_Reverse_Successfully]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
                cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse_Process))).ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString());
                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalRemark"] = txtProcessedReversalRemark.Text.Trim();
                Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblEmployeeDeductionNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Process_Reverse_Failed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }

        #endregion

        #region Hold_Record

        protected void Hold_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["RM_ACC_TEmployeeDeduction_DataSet"]).Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]));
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, Convert.ToInt32(ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
                ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
                Set_Control_Value_From_DataSet((Session["RM_ACC_TEmployeeDeduction_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region  btnPrint_Click

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TEmployee_Deduction.rpt"));
            if (objWS_Report.Employee_Deduction(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["EmployeeDeductionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EmployeeDeductionID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(false, false, sender);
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
                                        varError_Number = Insert_Record(false, sender);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    Update_Record(true, false, sender);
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
                            case (byte)BL_Common.Common.Enum_Common_Status.Process:
                                {
                                    Update_Record(false, true, sender);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    Reverse_Record(sender);
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process:
                                {
                                    Reverse_Processed_Record(sender);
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
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, false, sender);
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
                                varError_Number = Insert_Record(true, sender);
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
                    SearchResult = objWS_Account.RM_ACC_TEmployeeDeduction_Search(objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(ViewState["EmployeeDeductionID"]), 0, 0, txtEmployeeDeductionNumber.Text.Trim(),
                    objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, txtProcessedReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, "",
                    objLogin_Information.NullDate, "", "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.RM_ACC_TEmployeeDeduction_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtEmployeeDeductionNumber.Text.Trim(),
                        Convert.ToDateTime(DtpDeductionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpDeductionDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(hdfEmployeeDeductionAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeDeductionAccountDefinationID.Value),
                        txtReversalNumber.Text.Trim(),
                        Convert.ToDateTime(DTPReversalDate.SelectedDate == null? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReversalDate.SelectedDate.ToString()))),
                        txtProcessedReversalNumber.Text.Trim(),
                        Convert.ToDateTime(DtpProcessedReversalDate.SelectedDate == null? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessedReversalDate.SelectedDate.ToString()))),
                        Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)),
                        Convert.ToByte(txtNumberOfInstallments.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNumberOfInstallments.Text)),
                        Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                        Convert.ToDateTime(DTPReceiptDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPReceiptDueDate.SelectedDate.ToString()))),
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(DTPInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DTPInstrumentDate.SelectedDate.ToString()))),
                        txtRemark.Text.Trim(), txtReversalRemark.Text, txtProcessedReversalRemark.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["RM_ACC_TEmployeeDeduction_DataSet"] = Sql_MyDataSet;
                    Session["RM_ACC_TEmployeeDeduction_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["RM_ACC_TEmployeeDeduction_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["RM_ACC_TEmployeeDeduction_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_RM_ACC_TEmployeeDeduction].Rows.Count)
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void cmbReceiptRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBankCashCode.Text = "";
            txtBankCash.Text = "";
            hdfBankID.Value = "";
            hdfCashID.Value = "";

            txtInstrumentNumber.Text = "";
            DTPInstrumentDate.SelectedDate = null; 

            Set_Receipt_Route_And_Mode();
            Set_Instrument_Related_Controls();
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void cmbReceiptMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtInstrumentNumber.Text = "";
            DTPInstrumentDate.SelectedDate =null;
            Set_Instrument_Related_Controls();
            Set_Focus_To_Next_Control(sender as Control);
        }

        private void Set_Instrument_Related_Controls()
        {
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue)!=0)
            {
                if ((Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)))
                {
                    txtInstrumentNumber.Enabled = true;
                    DTPInstrumentDate.Enabled = true;
                    txtBankCharges.Enabled = true;
                    if (Convert.ToByte(cmbReceiptMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        lblBankCash.Font.Bold = false;
                        rqfvBankCash.Enabled = false;
                        lblInstrumentDate.Font.Bold = false;
                        lblInstrumentNumber.Font.Bold = false;
                        rqfvInstrumentNumber.Enabled = false;
                        rqfvInstrumentDate.Enabled = false;
                        txtInstrumentNumber.Enabled = false;
                        DTPInstrumentDate.Enabled = false;

                        txtBankCharges.Text = "";
                        txtBankCharges.Enabled = false;
                    }
                    else
                    {
                        lblBankCash.Font.Bold = true;
                        rqfvBankCash.Enabled = true;
                        lblInstrumentDate.Font.Bold = true;
                        lblInstrumentNumber.Font.Bold = true;
                        rqfvInstrumentNumber.Enabled = true;
                        rqfvInstrumentDate.Enabled = true;

                        //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)))
                        //{

                        //}
                        //else
                        //{
                        //    lblBankCash.Font.Bold = false;
                        //    rqfvBankCash.Enabled = false;
                        //    lblInstrumentDate.Font.Bold = false;
                        //    lblInstrumentNumber.Font.Bold = false;
                        //    rqfvInstrumentNumber.Enabled = false;
                        //    rqfvInstrumentDate.Enabled = false;
                        //}
                    }

                }
                else
                {
                    lblBankCash.Font.Bold = true;
                    rqfvBankCash.Enabled = true;

                    //if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash) && cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)))
                    //{
                    //    lblBankCash.Font.Bold = true;
                    //    rqfvBankCash.Enabled = true;
                    //}
                    //else
                    //{
                    //    lblBankCash.Font.Bold = false;
                    //    rqfvBankCash.Enabled = false;
                    //}
                    lblInstrumentDate.Font.Bold = false;
                    lblInstrumentNumber.Font.Bold = false;
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;
                    txtInstrumentNumber.Enabled = false;
                    DTPInstrumentDate.Enabled = false;
                    txtBankCharges.Text = "";
                    txtBankCharges.Enabled = false;
                }
            }
            else
            {
                lblBankCash.Font.Bold = false;
                rqfvBankCash.Enabled = false;

                lblInstrumentDate.Font.Bold = false;
                lblInstrumentNumber.Font.Bold = false;
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                txtInstrumentNumber.Enabled = false;
                DTPInstrumentDate.Enabled = false;
                txtBankCharges.Text = "";
                txtBankCharges.Enabled = false;
            }
            txtNetReceipt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) - Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        protected void txtDeductionAmount_TextChanged(object sender, EventArgs e)
        {
            Set_Installment_Amount();
            txtOpeningAmount.Text = txtDeductionAmount.Text;
            txtNetReceipt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) - Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
            Set_Focus_To_Next_Control(txtDeductionAmount);
        }

        protected void txtNumberOfInstallments_TextChanged(object sender, EventArgs e)
        {
            Set_Installment_Amount();
            Set_Focus_To_Next_Control(txtNumberOfInstallments);
        }

        protected void txtBankCharges_TextChanged(object sender, EventArgs e)
        {
            txtNetReceipt.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text)) - Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
           
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction) + ",'" + ViewState["EmployeeDeductionID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_System_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), (Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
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
                                txtEmployeeDeductionNumber.Text = ViewState["EmployeeDeductionNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["EmployeeDeductionNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["EmployeeDeductionNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["EmployeeDeductionNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["EmployeeDeductionNo"];
                                }
                            }
                            ViewState["EmployeeDeductionNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                //{
                                                //    Set_Numbering_System_ViewState();
                                                //}
                                                //else
                                                //{
                                                //    cmbNumberingSystem.Items.Clear();
                                                //    txtNumberingTypeDescription.Text = "";
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                //}
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                //txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeDeductionNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtEmployeeDeductionNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                            if (txtEmployeeDeductionNumber.Text != "")
                                            {
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeDeductionNumber);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReversalNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                            if (txtReversalNumber.Text != "")
                                            {
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                                            }
                                        }

                                        //if (varSearchComponent[2].ToString() == txtProcessedReversalNumber.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(txtProcessedReversalNumber);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        //    ViewState["Search_From_TextChange"] = true;
                                        //    if (txtProcessedReversalNumber.Text != "")
                                        //    {
                                        //        btnSearch_Click(sender, e);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessedReversalNumber);
                                        //    }
                                        //}
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_System_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(sender as Control);
                                                }
                                            }
                                            else
                                            {
                                                ViewState["AutomaticNumberingSystem"] = false;
                                                lblEmployeeDeductionNumber.Font.Bold = true;
                                                lblEmployeeDeductionNumber.Font.Italic = true;
                                                rqfvEmployeeDeductionNumber.Enabled = true;
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value) != 0)
                                            {
                                                hdfEmployeeEarningID.Value = "";
                                                hdfEmployeeEarningReferenceID.Value = "";
                                                txtEmployeeEarningNumber.Text = "";
                                                txtEmployeeEarningDate.Text = "";
                                                txtEarningAmount.Text = "";
                                                txtEarningBalanceAmount.Text = "";

                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtEmployeeEarningNumber.ID, (sender as Control).ID, true);
                                            }
                                            Set_Focus_To_Next_Control(txtEmployeeCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeDeductionAccountDefinationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeDeductionAccountDefinationID);
                                            varControlArrayList.Add(txtEmployeeDeductionAccountDefinationCode);
                                            varControlArrayList.Add(txtEmployeeDeductionAccountDefination);
                                            varControlArrayList.Add(hdfEmployeeEarningAccountDefinationID);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfEmployeeEarningAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningAccountDefinationID.Value) != 0)
                                            {
                                                lblEmployeeEarningNumber.Font.Bold = true;
                                                rqfvEmployeeEarningNumber.Enabled = true;
                                                txtEmployeeEarningNumber.ReadOnly = false;
                                                imgbtnEmployeeEarningNumber.Enabled = true;
                                            }
                                            else
                                            {
                                                lblEmployeeEarningNumber.Font.Bold = false;
                                                rqfvEmployeeEarningNumber.Enabled = false;
                                                txtEmployeeEarningNumber.ReadOnly = true;
                                                imgbtnEmployeeEarningNumber.Enabled = false;
                                            }

                                            if (Convert.ToInt32(hdfEmployeeEarningID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeEarningID.Value) != 0)
                                            {
                                                hdfEmployeeEarningID.Value = "";
                                                hdfEmployeeEarningReferenceID.Value = "";
                                                txtEmployeeEarningNumber.Text = "";
                                                txtEmployeeEarningDate.Text = "";
                                                txtEarningAmount.Text = "";
                                                txtEarningBalanceAmount.Text = "";

                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtEmployeeEarningNumber.ID, (sender as Control).ID, true);
                                            }

                                            Set_Focus_To_Next_Control(txtEmployeeDeductionAccountDefinationCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeEarningNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeEarningID);
                                            varControlArrayList.Add(hdfEmployeeEarningReferenceID);
                                            varControlArrayList.Add(txtEmployeeEarningNumber);
                                            varControlArrayList.Add(txtEmployeeEarningDate);
                                            varControlArrayList.Add(txtEarningAmount);
                                            varControlArrayList.Add(txtEarningBalanceAmount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtEmployeeEarningNumber);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankID);
                                            varControlArrayList.Add(txtBankCashCode);
                                            varControlArrayList.Add(txtBankCash);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtBankCashCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCashID);
                                            varControlArrayList.Add(txtBankCashCode);
                                            varControlArrayList.Add(txtBankCash);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtBankCashCode);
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

        #region ajxmngr_AjaxRequest

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #endregion

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value == "")
            {
                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            if (txtDeductionAmount.Text == "")
            {
                ajxmngr.Alert((Session["RM_ACC_TEmployeeDeduction_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction) + "," + Convert.ToInt32(ViewState["EmployeeDeductionID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtEmployeeCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtEmployee.Text.Trim()) + "','" + Convert.ToDecimal(txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDeductionAmount.Text.Trim()) + "',0,false)", true);
        }

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == DtpDeductionDate.ID)
        //    {
        //        calDeductionDate.VisibleDate = varDate;
        //        calDeductionDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == DtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == DTPReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == DTPReceiptDueDate.ID)
        //    {
        //        calReceiptDueDate.VisibleDate = varDate;
        //        calReceiptDueDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == DTPInstrumentDate.ID)
        //    {
        //        calInstrumentDate.VisibleDate = varDate;
        //        calInstrumentDate.SelectedDate = varDate;
        //    }
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Calendar_Property(sender, varSelectedDate);
        //            Set_Focus_To_Next_Control((sender as TextBox));
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calDeductionDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDeductionDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDeductionDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DtpDeductionDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DtpEntryDate);
        //}

        //protected void calReceiptDueDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReceiptDueDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReceiptDueDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DTPReceiptDueDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DTPReversalDate);
        //}

        //protected void calInstrumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInstrumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calInstrumentDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DTPInstrumentDate);
        //}

        //protected void calProcessedReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceProcessedReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calProcessedReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DtpProcessedReversalDate);
        //}


    }
}
