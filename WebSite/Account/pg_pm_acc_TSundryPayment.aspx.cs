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
using AjaxControlToolkit;
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TSundryPayment : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Admin objWS_Admin;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_pm_acc_TSundryPayment = 0;
        const byte pconstDataSet_Table_pm_acc_TSundryPaymentDetail = 0;

        const string pconst_grdAccountingInformation_Edit = "Edit";
        const string pconst_grdAccountingInformation_Delete = "Delete";
        const string pconst_grdAccountingInformation_IsCapital = "IsCapital";
        const string pconst_grdAccountingInformation_SundryPaymentDetailID = "SundryPaymentDetailID";
        const string pconst_grdAccountingInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAccountingInformation_SundryPaymentID = "SundryPaymentID";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountingInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountingInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdAccountingInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdAccountingInformation_Amount = "Amount#";
        const string pconst_grdAccountingInformation_TotalAmount = "Amount";
        const string pconst_grdAccountingInformation_CreditDebitID = "CreditDebitID";
        const string pconst_grdAccountingInformation_BaseAmount = "BaseAmount";
        const string pconst_grdAccountingInformation_TotalBaseAmount = "BaseAmount";
        const string pconst_grdAccountingInformation_IsPrepaymentExpense = "IsPrepaymentExpense";
        const string pconst_grdAccountingInformation_StartDate = "StartDate";
        const string pconst_grdAccountingInformation_EndDate = "EndDate";
        const string pconst_grdAccountingInformation_CostCenter = "CostCenter";
        const string pconst_grdAccountingInformation_Remark = "Remark";
        const string pconst_grdAccountingInformation_Remark1 = "Remark1";
        // const string pconst_grdAccountingInformation_Language = "Language";
        const string pconst_grdAccountingInformation_Createdby = "Createdby";
        const string pconst_grdAccountingInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountingInformation_ModificationDate = "ModificationDate";
        const string pconst_grdAccountingInformation_AllowOtherCurrency = "AllowOtherCurrency";
        //const string pconst_grdAccountingInformation_CostCenterMandatory = "CostCenterMandatory";

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";

        const string pconst_grdAccountingInformation_StartDate_TextBoxID = "txtStartDate";
        const string pconst_grdAccountingInformation_StartDate_CalendarID = "calStartDate";

        const string pconst_grdAccountingInformation_EndDate_TextBoxID = "txtEndDate";
        const string pconst_grdAccountingInformation_EndDate_CalendarID = "calEndDate";

        const int pconst_grdAccountingInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountingInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountingInformation_ColIndex_IsCapital = 2;
        const int pconst_grdAccountingInformation_ColIndex_SundryPaymentDetailID = 3;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdAccountingInformation_ColIndex_SundryPaymentID = 5;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountID = 6;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountCode = 7;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccount = 8;
        const int pconst_grdAccountingInformation_ColIndex_CurrencyID = 9;
        const int pconst_grdAccountingInformation_ColIndex_ExchangeRate = 10;
        const int pconst_grdAccountingInformation_ColIndex_Amount = 11;
        const int pconst_grdAccountingInformation_ColIndex_CreditDebitID = 12;
        const int pconst_grdAccountingInformation_ColIndex_BaseAmount = 13;
        const int pconst_grdAccountingInformation_ColIndex_IsPrepaymentExpense = 14;
        const int pconst_grdAccountingInformation_ColIndex_StartDate = 15;
        const int pconst_grdAccountingInformation_ColIndex_EndDate = 16;
        const int pconst_grdAccountingInformation_ColIndex_CostCenter = 17;
        const int pconst_grdAccountingInformation_ColIndex_Remark = 18;
        const int pconst_grdAccountingInformation_ColIndex_Remark1 = 19;
        const int pconst_grdAccountingInformation_ColIndex_Createdby = 20;
        const int pconst_grdAccountingInformation_ColIndex_CreationDate = 21;
        const int pconst_grdAccountingInformation_ColIndex_ModifyBy = 22;
        const int pconst_grdAccountingInformation_ColIndex_ModificationDate = 23;

        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();

                rqfvPaymentTo.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSundryPaymentNumber.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvVoucherDate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();

                rqvfCustomerCode.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqvfEmployee.ErrorMessage = "Please Provide Employee";
                rqvfSupplier.ErrorMessage = "Please Provide Supplier";
                rqfvPayee.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();

                rqfvPaymentAmount.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvBankCash.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();


                rqfvInstrumentDate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();


                rqfvPaymentMode.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvUsage.ErrorMessage = ("Please Select Usage.");


                if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Others))
                {
                    rqvfCustomerCode.Enabled = false;
                    rqfvPayee.Enabled = true;
                }
                else
                {
                    rqvfCustomerCode.Enabled = true;
                    rqfvPayee.Enabled = false;
                }
                rqfvSalesPerson.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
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
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            DataSet SQL_MyDataSet_CostCenter_Validation_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) &&
               Convert.ToByte(cmbPayMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;

                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] = SQL_MyDataSet_MultiLanguage_Information;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //.. Allow Future Tran. Date 
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) == 0)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(txtPayAmount.Text == "" ? "0" : txtPayAmount.Text) == 0)
                {
                    ajxmngr.Alert("Please Provide Pay Amount.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt16(cmbPaymentTo.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Others))
                {
                    decimal varPayAmount = (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())));

                    if (varPayAmount != Convert.ToDecimal(ViewState["TotalBaseAmount"]))
                    {
                        ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)//Allow
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Others))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountingInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0], pconst_grdAccountingInformation_GeneralLedgerAccountCode, pconst_grdAccountingInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                    //{
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAccountingInformation, (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAccountingInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountID, pconst_grdAccountingInformation_ColIndex_CurrencyID) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //}
                }

                if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer) || Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier) || Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee))
                {
                    if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] == null)
                    {
                        WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                        SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, false);
                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0)
                        {
                            ajxmngr.Alert("Please Provide Cost Center");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] != null)
                    {
                        if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables[0].Select("Delete = False").Length == 0)
                        {
                            ajxmngr.Alert("Please Provide Cost Center");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables[0.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCostCenterDetail_CreditDebitID, pconst_grdCostCenterDetail_Amount, pconst_grdCostCenterDetail_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCostCenterDetail);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                        {
                            int varSundryPaymentDetailID;
                            decimal varAmount;
                            varSundryPaymentDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_SundryPaymentDetailID]);
                            varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1)]);

                            bool varIsExist = false;
                            varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_GeneralLedgerAccountID.Remove(pconst_grdAccountingInformation_GeneralLedgerAccountID.Length - 1)]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                            if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables.Contains(i.ToString()) == false)
                            {
                                WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                                SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSundryPaymentDetailID, false);

                                if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0 && varIsExist == true)
                                {
                                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                                {
                                    if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                            else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables.Contains(i.ToString()) == true)
                            {
                                if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0 && varIsExist == true)
                                {
                                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                    //ajxmngr.Alert("Please Provide Cost Center");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }

                /* Authorize, Process Validation */

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndProcess))
                //{
                int varReturnValue = 0;

                byte EmployeeUsage = 0;
                EmployeeUsage = Convert.ToByte(cmbUsage.SelectedValue);
                if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee) && 
                    BL_Common.Form_Common_Method.Check_Accountdefination_GL(
                        Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                       Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbPayCurrency.SelectedValue), 0,
                        Convert.ToDateTime(dtpVoucherDate.SelectedDate), EmployeeUsage,
                       //Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance),
                       0,
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One)

                  )
                {
                    ajxmngr.Alert("General Ledger Account is not available for : " + txtEmployeeCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //// For Suppiler 30/08/2017
                if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier) && 
                    (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                   Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                   objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbPayCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                   Convert.ToDateTime(dtpVoucherDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                   0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                   Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One)))
                {
                    ajxmngr.Alert("General Ledger Account is not available for : " + txtSupplierCode.Text);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                decimal varPaymentLimit = 0;

                varReturnValue = objWS_Account.PM_ACC_TSundryPayment_SavingValidations(Session, Convert.ToByte(cmbPaymentTo.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"].ToString()), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPaymentTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaymentTypeID.Value), Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value), Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), 0,
                    (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out varPaymentLimit,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
);

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed:
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed]["Description"].ToString() + varPaymentLimit);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentTypeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                        {

                            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                            {
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                            else
                            {
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }

                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo:
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }

                if (grdAccountingInformation.Items.Count > 0)
                {
                    for (int i = 0; i < (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                        {
                            varReturnValue = (objWS_Account.PM_ACC_TSundryPayment_SavingValidations_Detail(
                                            Convert.ToInt32((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows[i]["GeneralLedgerAccountID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString()), Convert.ToByte((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows[i]["CurrencyID"]), objLogin_Information.LoginCompanyID, Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))), Convert.ToDecimal((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows[i]["ExchangeRate"]),
                                             Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                                    {
                                        ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_GeneralLedgerAccountCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_NotAllowed_ForSelectedCurrency]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CurrencyID, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Account_InvalidUserRights]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                    {
                                        ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_ExchangeRate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }

                            if (Convert.ToDecimal((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[pconstDataSet_Table_pm_acc_TSundryPaymentDetail].Rows[i]["ExchangeRate"]) <= 0)
                            {
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_ExchangeRate, true);
                            }

                            if (Convert.ToDecimal((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[pconstDataSet_Table_pm_acc_TSundryPaymentDetail].Rows[i]["Amount"]) <= 0)
                            {
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                            }

                        }
                        // cost center validation realted region
                        int varSundryPaymentDetailID;
                        decimal varAmount;
                        varSundryPaymentDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_SundryPaymentDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1)]);

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSundryPaymentDetailID, false);
                            SQL_MyDataSet_CostCenter_Validation_Information = SQL_MyDataSet_CostCenterDetail_Information;
                            SQL_MyDataSet_CostCenter_Validation_Information.Tables[0].TableName = i.ToString();
                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                            {
                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            SQL_MyDataSet_CostCenter_Validation_Information = (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)]) as DataSet;
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_GeneralLedgerAccountID.Remove(pconst_grdAccountingInformation_GeneralLedgerAccountID.Length - 1)]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
                        {
                            if (SQL_MyDataSet_CostCenter_Validation_Information.Tables.Contains(i.ToString()) == false)
                            {

                                //ajxmngr.Alert("Please provide cost center as It Is Madatory for GL");
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }

                            if (SQL_MyDataSet_CostCenter_Validation_Information.Tables[i.ToString()].Rows.Count == 0 && SQL_MyDataSet_CostCenter_Validation_Information.Tables.Contains(i.ToString()) == true)
                            {

                                //ajxmngr.Alert("Please provide cost center as It Is Madatory for GL");
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }

                        if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_IsPrepaymentExpense]) == true) &&
                            (
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_StartDate] == DBNull.Value || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_EndDate] == DBNull.Value))
                        // || (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_StartDate] != DBNull.Value && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_EndDate] == DBNull.Value)))
                        {

                            //ajxmngr.Alert("please provide both start and end date..");
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyOne]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_StartDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_StartDate] != DBNull.Value && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_EndDate] != DBNull.Value))
                        {
                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_StartDate]).Date >= Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_EndDate]).Date)
                            {
                                //ajxmngr.Alert("start date = end date not Allowed");
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }

                    }

                }
                //}
                decimal PaymentLimit = 0;
                string varErrormessage = "";
                // if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndProcess))
                // {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) && (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)))
                {
                    byte varReturnValue1 = 0;
                    varReturnValue1 = (objWS_Account.Check_PM_ACC_TSundryPayment_SavingValidation(
                        Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString()), Convert.ToInt32(BL_Common.Common.Enum_SituationID.Two), (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out PaymentLimit, out varErrormessage));
                    switch (varReturnValue1)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two:
                            {
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }



                    /* Reversal Validation */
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

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["pm_acc_TSundryPayment_DataSet"] == null ? null : (ViewState["pm_acc_TSundryPayment_DataSet"] as DataSet).Tables[pconstDataSet_Table_pm_acc_TSundryPayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["pm_acc_TSundryPayment_DataSet"] == null ? null : (ViewState["pm_acc_TSundryPayment_DataSet"] as DataSet).Tables[pconstDataSet_Table_pm_acc_TSundryPayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //    BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                ViewState["SundryPaymentID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SundryPaymentID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbPaymentTo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentToID"].ToString();
                chkIsPreExpense.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["IsPrepaymentExpense"]);
                //ViewState["PrepaymentExpense"] = chkIsPreExpense.Checked;

                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                SetControlsAsPerPayementTo();

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtSundryPaymentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpVoucherDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                //Set_Calendar_Property(dtpVoucherDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfPaymentTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayTypeUserDefineTypeID"].ToString();
                txtPaymentTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayTypeUserDefineTypeCode"].ToString();
                txtPaymentTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayTypeUserDefineType"].ToString();
                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                hdfEmployeeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployee.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Employee"].ToString();

                hdfSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();

                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();

                txtPayee.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Payee"].ToString();
                cmbPayCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtPayAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayAmount"].ToString());
                CalculateLocalAmount();
                cmbPaymentRoute.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                paymentMode();
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    hdfBankID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                    txtBankCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                    txtBankCashDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                }
                else
                {
                    hdfCashID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                    txtBankCashCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                    txtBankCashDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                }
                cmbPayCurrency.Enabled = false;
                cmbPayMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentDueDate"].ToString() == "")
                {
                    dtpPaymentDueDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpPaymentDueDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpPaymentDueDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]);
                    //Set_Calendar_Property(dtpPaymentDueDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]));
                }
                setEnableBankCash();

                //if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                //{
                cmbPayCurrency.Enabled = false;
                txtExchangeRate.ReadOnly = true;
                // }

                txtInstrumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpInstrumentDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(dtpInstrumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDate"].ToString() == "")
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }
                if (txtBankDate.SelectedDate != null)
                {
                    dtpVoucherDate.Enabled = false;
                }
                else
                {
                    dtpVoucherDate.Enabled = true;
                }
                txtAdjustmentAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["AdjustedAmount"].ToString());
                txtTotalDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["TotalDiscountAmount"].ToString());

                txtBankCharges.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankCharges"].ToString());
                txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["NetPayment"].ToString());

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //Grid New Code

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() == "")
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();
                txtProcessedReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionNumber"].ToString();


                if (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"].ToString() == "")
                {
                    dtpProcessedReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpProcessedReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpProcessedReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpProcessedReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"]));
                }
                txtProcessedReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalRemark"].ToString();

                cmbUsage.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["UsageID"].ToString();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                lblProcessedReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversedBy"].ToString();
                lblProcessedReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversedDate"].ToString());

                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblAuthorizationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblReversedDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblProcessedReversedDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversedDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["StatusID"]);

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count.ToString());

                cmbNumberingType.Enabled = false;
                cmbPaymentTo.Enabled = false;
                //statusChanged();
                ActivateRelatedButtons();
                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSundryPaymentID, int varReferenceID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varSundryPaymentID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountingInformation);

                    grdAccountingInformation.DataSource = (DataSet)ViewState["pm_acc_TSundryPaymentDetail"];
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSundryPaymentID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varSundryPaymentID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountingInformation);
                    ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["pm_acc_TSundryPaymentDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSundryPaymentID == 0 && varFromClearScreen == false)
                {
                    (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["pm_acc_TSundryPaymentDetail_Original"] = (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.PM_ACC_TSundryPayment_Search_Detail_Information(0, varReferenceID, varSundryPaymentID);

                    ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["pm_acc_TSundryPaymentDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["pm_acc_TSundryPayment_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SundryPaymentID"] = ViewState["SundryPaymentID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentToID"] = Convert.ToInt32(cmbPaymentTo.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["IsPrepaymentExpense"] = chkIsPreExpense.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtSundryPaymentNumber.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayTypeUserDefineTypeID"] = hdfPaymentTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayTypeUserDefineTypeCode"] = txtPaymentTypeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayTypeUserDefineType"] = txtPaymentTypeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Payee"] = txtPayee.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbPayCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["UsageID"] = cmbUsage.SelectedValue;
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDetailID"] = hdfBankID.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBankCashDescription.Text;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CashDetailID"] = hdfCashID.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtBankCashCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtBankCashDescription.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPayMode.SelectedValue;

                if (dtpPaymentDueDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentDueDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["AdjustedAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["TotalDiscountAmount"] = txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalDiscountAmount.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["BankCharges"] = txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["NetPayment"] = txtNetPayment.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetPayment.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                if (dtpProcessedReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversalRemark"] = txtReversalRemark.Text;
                Sql_MyDataSet.AcceptChanges();
                ViewState["pm_acc_TSundryPayment_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["PaymentTo"] = "";
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPaymentTo.SelectedValue = "1";
                chkIsPreExpense.Checked = false;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                setEnableBankCash();
                txtSundryPaymentNumber.Text = "";
                dtpVoucherDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                //txtRequestedDate.Text = "";
                hdfPaymentTypeID.Value = "";
                txtPaymentTypeCode.Text = "";
                txtPaymentTypeDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";
                txtPayee.Text = "";
                cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtPayAmount.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfBankID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCashDescription.Text = "";
                hdfCashID.Value = "";
                cmbPayMode.Items.Clear();
                cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                setEnableBankCash();
                dtpPaymentDueDate.SelectedDate = null;
                txtPaymentAmtLocal.Text = "";
                txtRemark.Text = "";

                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtBankDate.SelectedDate = null;
                txtAdjustmentAmount.Text = "";
                txtTotalDiscountAmount.Text = "";
                txtProcessedReversalRemark.Text = "";
                dtpProcessedReversalDate.SelectedDate = null;
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                cmbPayCurrency.Enabled = true;
                currencyChange();
                //Grid New Code
                ViewState["SundryPaymentID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                //(ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows.Clear();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                dtpVoucherDate.Enabled = true;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] = null;
                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");
                cmbPayCurrency.Enabled = true;
                lblStatusSet.Text = "";
                txtReversalRemark.Text = "";
                dtpReversalDate.SelectedDate = null;

                txtProcessedReversalNumber.Text = "";
                dtpProcessedReversalDate.SelectedDate = null;
                hdfProcessedReversalID.Value = "";
                txtProcessedReversalRemark.Text = "";

                //Set_Calendar_Property(txtVoucherDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtPaymentDueDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtInstrumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtProcessedReversalDate, objLogin_Information.ServerDate);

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
                cmbUsage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls(true);
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value(true);
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                cmbNumberingType.Enabled = true;
                cmbPaymentTo.Enabled = true;
                //rqfvSalesPerson.Enabled = false;
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                SetControlsAsPerPayementTo();
                ActivateRelatedButtons();
                //statusChanged();
                Session["pm_acc_TSundryPayment_DataAdapter"] = null;
                ViewState["pm_acc_TSundryPayment_DataSet"] = null;
                Set_Operation_Button();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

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

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentTo, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pm_acc_paymentto, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUsage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pm_acc_paymentto, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUsage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt), objLogin_Information.LoginLanguageID, true);
        }

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value(bool varSearchNumberingSystem)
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
                    //if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    // {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    // }
                }
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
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

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpVoucherDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //txtRequestedDate.Text = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpPaymentDueDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            Fill_Combo();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbPaymentTo.SelectedValue = "1";
            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            cmbPayCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);

            Set_Value_To_DateTime_Controls();
            Search_PaymentType();
            SetControlsAsPerPayementTo();
            ViewState["FromPageLoad"] = true;
            currencyChange();
            cmbPaymentRoute.SelectedValue = "1";
            cmbPaymentRoute_SelectedIndexChanged(null, null);
            paymentMode();
            Set_Default_OU_Value(varSearchNumberingSystem);
        }

        protected void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = true;
            }
            else if (Convert.ToByte(cmbPayCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                if (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtExchangeRate.Text = "";
                }
                else
                {
                    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                }
                txtExchangeRate.ReadOnly = false;
            }
            CalculateLocalAmount();
        }

        //private void Get_ExchangeRateDetail()
        //{
        //    int varError_Number = 0;

        //    decimal varExchangeRate;
        //    decimal varTolerancePercentage;
        //    decimal varToleranceLimit;

        //    varError_Number = objWS_Account.Get_ExchangeRateDetail(Convert.ToDateTime(txtVoucherDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVoucherDate.Text))), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID), out varExchangeRate, out varTolerancePercentage, out varToleranceLimit);
        //    if ((varToleranceLimit != 0) || (varTolerancePercentage != 0))
        //    {
        //        txtExchangeRate.Text = Convert.ToString(varExchangeRate);
        //        hdfToleranceLimit.Value = Convert.ToString(varToleranceLimit);
        //        hdfTolerancePercentage.Value = Convert.ToString(varTolerancePercentage);
        //    }
        //    txtExchangeRate.ReadOnly =false;
        //}

        //protected void Set_MultiLanguage_Attribute()
        //{

        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReversalRemark) + "')");
        //    }
        //    else if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReceiptRoute_ReversalRemark) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_ReceiptRoute_ReversalRemark) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "',0,0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "',0,0,true,0)");
        //    }

        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            Page page = HttpContext.Current.CurrentHandler as Page;
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) &&
               Convert.ToByte(cmbPayMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)))
                //{
                //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Four;
                //}
            }
            //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}
            //if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse_Process)))
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + ",'" + ViewState["SundryPaymentID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtSundryPaymentNumber, txtSundryPaymentNumber.ID, imgbtnSundryPaymentNumber.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPaymentTypeCode, txtPaymentTypeCode.ID, imgbtnPaymentTypeCode.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType));
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtCustomerCode.ID, imgbtnSupplier.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtProcessedReversalNumber, txtProcessedReversalNumber.ID, imgbtnProcessedReversal.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_ProcessedReversal);

            //if(cmbPaymentTo.SelectedValue==Convert.ToByte(BL_Common.Common.))
            if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, txtSalesPersonCode.ID, "", 0, "");
            }

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);

        }

        protected void imgbtnSundryPaymentNumber_click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtSundryPaymentNumber.Text.Trim(), true, true, txtSundryPaymentNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, txtSundryPaymentNumber.Text, BL_Common.Common.Enum_SituationID.One);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtSundryPaymentNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtSundryPaymentNumber);
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnPaymentTypeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPaymentTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesPersonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesPersonCode_TextChanged(sender, e);
        }
        protected void imgbtnBankCashCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashCode_TextChanged(sender, e);
        }

        protected void imgbtnProcessedReversal_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessedReversalNumber_TextChanged(sender, e);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                string pattern = "[\\~#%&*{}/:<>?|\"-]";
                string replacement = "-";
                Regex regEx = new Regex(pattern);
                string varCode = Regex.Replace(regEx.Replace(txtSundryPaymentNumber.Text.Trim(), replacement), @"\s+", " ");
                lnkbtnUploadDocument.Enabled = true;
                string varFormName = "SUNDRY PAYMENT DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.SundryPayment;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["SundryPaymentID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSundryPayment);

                    Set_Default_Value_In_Controls(true);

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["SundryPaymentID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["PaymentTo"] = "";
                    //SetControlsAsPerPayementTo();
                    Set_Validator_Error_Message();

                    //statusChanged();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Remark1].Visible = false;
                        //grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_Language].Visible = fal;
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtSundryPaymentNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();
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


        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, bool varFromProcess, out int varSundryPaymentID, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            string varTransactionnumberout = "";
            varSundryPaymentID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.PM_ACC_TSundryPayment_Insert(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            1,
                            Convert.ToByte(cmbPaymentTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentTo.SelectedValue),
                            chkIsPreExpense.Checked,
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtSundryPaymentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfPaymentTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaymentTypeID.Value),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            txtPayee.Text.Trim(),
                            Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                            Convert.ToDecimal(txtPayAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())),
                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                            Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                            txtInstrumentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim())),
                            Convert.ToDecimal(txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalDiscountAmount.Text.Trim())),
                            Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text.Trim())),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, varFromProcess, (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet))),
                            ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Copy()),
                       out varTransactionnumberout,
                       Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                       Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                       Convert.ToByte(cmbUsage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsage.SelectedValue));

                if (varError_Number == 0)
                {
                    //if (varFromAuthorized)
                    //{
                    //    cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                    //    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    //}
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["SundryPaymentNo"] = varTransactionnumberout;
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
                ajxmngr.Alert(ex.Message);
                varError_Number = -1;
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
        private int Update_Record(bool varFromAuthorized, bool varFromProcess, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.PM_ACC_TSundryPayment_Update(
                        Convert.ToInt32(ViewState["SundryPaymentID"]),
                        Convert.ToInt32(ViewState["ReferenceID"]), chkIsPreExpense.Checked, txtSundryPaymentNumber.Text,
                        Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPaymentTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaymentTypeID.Value),
                        Convert.ToByte(cmbPaymentTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentTo.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        txtPayee.Text.Trim(),
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                        Convert.ToDecimal(txtPayAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())),
                        Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToByte(cmbPayMode.SelectedValue == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                        Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text.Trim())),
                        Convert.ToDecimal(txtTotalDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalDiscountAmount.Text.Trim())),
                        Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text.Trim())),
                        txtRemark.Text.Trim(),
                        (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, varFromProcess, (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Copy()),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet))),
                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Copy())
                        , Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                       Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                       Convert.ToByte(cmbUsage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsage.SelectedValue));

                if (varError_Number == 0)
                {
                    //if (varFromAuthorized)
                    //{
                    //    cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                    //    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    //}
                    //if (varFromProcess)
                    //{
                    //    cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)).ToString();
                    //    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    //}

                    cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process)).ToString();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    lblStatusSet.Text = cmbStatus.SelectedItem.Text;
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["pm_acc_TSundryPayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                ajxmngr.Alert(ex.Message);
                varError_Number = -1;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        //#region Cancel_Record

        //protected void Cancel_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Reversal, 0, Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()
        //        ))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
        //        //ViewState["StatusID"] = cmbStatus.SelectedValue;

        //        ((DataSet)ViewState["pm_acc_TSundryPayment_DataSet"]).Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["pm_acc_TSundryPayment_DataSet"]).Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate.ToString();
        //        ((DataSet)ViewState["pm_acc_TSundryPayment_DataSet"]).Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();

        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblSundryPaymentNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        ////protected void Reverse_Record()
        ////{
        ////    string varOutputReversalTransactionNumber = "";
        ////    if (BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Reversal, 0, Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet).Copy())) == 0)
        ////    {
        ////        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse));
        ////        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse));
        ////        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        ////        ViewState["StatusID"] = cmbStatus.SelectedValue;
        ////        Set_Operation_Button();
        ////    }
        ////    else
        ////    {
        ////        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        ////        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        ////    }
        ////}

        //#endregion

        //#region Reverse_Processed_Record

        //protected void Reverse_Processed_Record(object sender)
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_ProcessedReversal, 0, Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString()))), txtProcessedReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Process_Reverse_Successfully]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
        //        cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse_Process))).ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;

        //        ((DataSet)ViewState["pm_acc_TSundryPayment_DataSet"]).Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["pm_acc_TSundryPayment_DataSet"]).Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalTransactionDate"] = dtpProcessedReversalDate.SelectedDate.ToString();
        //        ((DataSet)ViewState["pm_acc_TSundryPayment_DataSet"]).Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessedReversalRemark"] = txtProcessedReversalRemark.Text.Trim();

        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblSundryPaymentNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Process_Reverse_Failed]["Description"].ToString());
        //    }
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //}

        //#endregion

        //#region Hold_Record

        //protected void Hold_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold), 0, false, 0, null, null) == 0)
        //    {
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold));
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Hold));
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldSuccessfully)]["Description"].ToString();
        //        //ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_HoldFailed)]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion

        //#region Release_Record

        //protected void Release_Record(object sender)
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release), 0, false, 0, null, null) == 0)
        //    {
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release));
        //        //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton_Top, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Release));
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleasedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReleaseFailed)]["Description"].ToString());

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}

        //#endregion


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_TSundry_payment.rpt"));
            if (objWS_Report.Sundry_Payment(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["SundryPaymentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            //Grid New Code
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varSundryPaymentID = 0;
                        int varError_Number = 0;
                        // switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        // {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true, true, sender);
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
                            varError_Number = Insert_Record(true, true, out varSundryPaymentID, sender);
                        }
                        // }
                        //break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        {
                            //Update_Record(true, false, sender);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                            }
                        }
                        //break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Process:
                        //    {
                        //        Update_Record(false, true, sender);
                        //        if (varError_Number == 0)
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
                        //        }
                        //        else
                        //        {
                        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
                        //        }
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                        //    {
                        //        Reverse_Record(sender);
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Reverse_Process:
                        //    {
                        //        Reverse_Processed_Record(sender);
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

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            int varError_Number = 0;
        //            int varSundryPaymentID = 0;
        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(true, false, sender);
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
        //                        varError_Number = Insert_Record(true, false, out varSundryPaymentID, sender);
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

        //protected void btnSaveAndProcess_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndProcess, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            int varError_Number = 0;
        //            int varSundryPaymentID = 0;
        //            //switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            //{
        //               // case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(false, true, sender);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
        //                        }
        //                    }
        //                    else
        //                    {
        //                        varError_Number = Insert_Record(false, true, out varSundryPaymentID, sender);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Successfully]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Processed_Failed]["Description"].ToString());
        //                        }
        //                    }
        //                    //break;
        //            //}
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
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.PM_ACC_TSundryPayment_Search(
                    0,
                    0,
                    0, 0, 0,
                    txtSundryPaymentNumber.Text.Trim(),
                    objLogin_Information.NullDate,
                    "", objLogin_Information.NullDate, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, "", 0, 0, 0, 0, 0, objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.PM_ACC_TSundryPayment_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0,
                        0,
                        Convert.ToByte(cmbPaymentTo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentTo.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtSundryPaymentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                        txtProcessedReversalNumber.Text.Trim(),
                        Convert.ToDateTime(dtpProcessedReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpProcessedReversalDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPaymentTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaymentTypeID.Value),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        txtPayee.Text.Trim(),
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                        Convert.ToDateTime(dtpPaymentDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpPaymentDueDate.SelectedDate.ToString()))),
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                        txtRemark.Text.Trim(), txtReversalRemark.Text, txtProcessedReversalRemark.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["pm_acc_TSundryPayment_DataSet"] = Sql_MyDataSet;
                    Session["pm_acc_TSundryPayment_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    //cmbPaymentTo.Enabled = true;

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{

        //    int varError_Number = 0;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    objWS_Account = new WS_DentaSoft.WS_Account();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)ViewState["pm_acc_TSundryPayment_DataSet"];

        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count;

        //        int varDeletedSundryPaymentID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SundryPaymentID"]);
        //        int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

        //        //$$$ If delete from dataset is successful
        //        if (Delete_From_DataSet(Sql_MyDataSet))
        //        {
        //            //*** Screen wise changes for parameter
        //            varError_Number = objWS_Account.PM_ACC_TSundryPayment_Delete(varDeletedSundryPaymentID, varReferenceID);

        //            //$$$ If delete from database is successful
        //            if (varError_Number == 0)
        //            {
        //                Sql_MyDataSet.AcceptChanges();
        //                ViewState["pm_acc_TSundryPayment_DataSet"] = Sql_MyDataSet;

        //                //$$$ If only one record was present and that was deleted suceessfully.
        //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
        //                {
        //                    Clear_Page_Control();
        //                    Set_Operation_Button();
        //                }
        //                else
        //                {
        //                    //$$$ If last record was deleted and that was deleted suceessfully.
        //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
        //                    {
        //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
        //                    }
        //                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
        //                    Set_Navigate_Button();

        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
        //                }
        //            }
        //            else
        //            {
        //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
        //                }
        //                else
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //                }
        //            }
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        objWS_Account = null;
        //        Sql_MyDataSet = null;
        //    }
        //}


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["pm_acc_TSundryPayment_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["pm_acc_TSundryPayment_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count)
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

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["pm_acc_TSundryPayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

                Set_Control_Value_From_DataSet((ViewState["pm_acc_TSundryPayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)ViewState["pm_acc_TSundryPayment_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Control_Value_From_DataSet((ViewState["pm_acc_TSundryPayment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);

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

        protected void grdAccountingInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAccountingInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountingInformation, (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[pconstDataSet_Table_pm_acc_TSundryPaymentDetail], pconst_grdAccountingInformation_Edit, pconst_grdAccountingInformation_Delete, i);
                    //for (int j = 0; j < (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_StartDate].Controls.Count); j++)
                    //{
                    //    if ((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_StartDate].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_StartDate].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_StartDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_StartDate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }
                    //}
                    //for (int j = 0; j < (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_EndDate].Controls.Count); j++)
                    //{
                    //    if ((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_EndDate].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountingInformation.Items[i][pconst_grdAccountingInformation_EndDate].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_EndDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountingInformation.Items[i][pconst_grdAccountingInformation_EndDate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }
                    //}
                }

                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAccountingInformation, pconst_grdAccountingInformation_ExchangeRate, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_BaseAmount, pconst_grdAccountingInformation_BaseAmount, pconst_grdAccountingInformation_CreationDate, pconst_grdAccountingInformation_ModificationDate);
        }

        protected void grdAccountingInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountingInformation.DataSource = (DataSet)ViewState["pm_acc_TSundryPaymentDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAccountingInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdAccountingInformation_BaseAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdAccountingInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdAccountingInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_BaseAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit));

                if (Convert.ToByte((item[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                {
                    (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                    (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }

                if ((item[pconst_grdAccountingInformation_IsPrepaymentExpense].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox).Enabled = true;
                    (item[pconst_grdAccountingInformation_EndDate].FindControl("txtEndDate") as TextBox).Enabled = true;
                }
                //else
                //{
                //    (item[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox).Text = "";
                //    (item[pconst_grdAccountingInformation_EndDate].FindControl("txtEndDate") as TextBox).Text = "";
                //    (item[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox).Enabled = false;
                //    (item[pconst_grdAccountingInformation_EndDate].FindControl("txtEndDate") as TextBox).Enabled = false;
                //}

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdAccountingInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
                }

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountingInformation, pconst_grdAccountingInformation_StartDate, pconst_grdAccountingInformation_StartDate_TextBoxID, pconst_grdAccountingInformation_StartDate_CalendarID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountingInformation, pconst_grdAccountingInformation_EndDate, pconst_grdAccountingInformation_EndDate_TextBoxID, pconst_grdAccountingInformation_EndDate_CalendarID);

                varModuleDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text);

                ViewState["RowIndex"] = grdAccountingInformation.Items.Count;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdAccountingInformation, pconst_grdAccountingInformation_ExchangeRate, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_BaseAmount, pconst_grdAccountingInformation_CreationDate, pconst_grdAccountingInformation_ModificationDate);
            }
            //if (e.Item is GridCommandItem)
            //{
            //    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), 0);
            //    hdfFixedColumnText1.Value = pconst_grdAccountingInformation_GeneralLedgerAccountCode + "," + pconst_grdAccountingInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdAccountingInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAccountingInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);


                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_IsCapital].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_IsCapital].Controls[0] as CheckBox).CheckedChanged += new EventHandler(IsCapital_CheckedChanged);

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_IsPrepaymentExpense].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_IsPrepaymentExpense].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkIsPrepaymentExpense_CheckedChanged);

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_BaseAmount].Controls[0] as TextBox));
            }
        }

        //Grid New Code
        protected void grdAccountingInformation_ItemCommand(object source, GridCommandEventArgs e)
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
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["pm_acc_TSundryPaymentDetail"] = null;
                ViewState["pm_acc_TSundryPaymentDetail"] = (ViewState["pm_acc_TSundryPaymentDetail_Original"] as DataSet).Copy();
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
                    if (cmbPaymentTo.SelectedValue != "")
                    {
                        if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
                        {
                            ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                            e.Canceled = true;
                        }
                        if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee))
                        {
                            ajxmngr.Alert("Can Not Insert Record For Sundry Payment - Employee");
                            e.Canceled = true;
                        }
                        if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier))
                        {
                            ajxmngr.Alert("Can Not Insert Record For Sundry Payment - Supplier");
                            e.Canceled = true;
                        }
                        else
                        {
                            if (grdAccountingInformation.EditItems.Count != 0 || grdAccountingInformation.MasterTableView.IsItemInserted == true)
                            {
                                e.Canceled = true;
                            }
                        }
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pm_acc_TSundryPaymentDetail"];
                ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdAccountingInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            decimal varTotalBaseAmount = 0;
            if ((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdAccountingInformation_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdAccountingInformation_TotalAmount]);
                        varTotalBaseAmount = varTotalBaseAmount + Convert.ToDecimal(row[pconst_grdAccountingInformation_TotalBaseAmount]);
                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdAccountingInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                ViewState["TotalAmount"] = varTotalAmount;
            }
            if (e.Column.UniqueName == pconst_grdAccountingInformation_BaseAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalBaseAmount.ToString());
                ViewState["TotalBaseAmount"] = varTotalBaseAmount;
            }

        }
        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAccountingInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_CurrencyID)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdAccountingInformation_ExchangeRate)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_ExchangeRate, false);
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());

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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pm_acc_TSundryPaymentDetail"];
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
                                DataSet_Row[pconst_grdAccountingInformation_SundryPaymentDetailID] = 0;
                                //DataSet_Row[pconst_grdAccountingInformation_ActualRate] = grdAccountingInformation.Items[e.Item.ItemIndex][pconst_grdAccountingInformation_ActualRate].ToString();

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAccountingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAccountingInformation_Edit] = true;
                                ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountingInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pm_acc_TSundryPaymentDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountingInformation_Delete].ToString()));
                    ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                e.Canceled = true;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        //protected void CalculateAmount(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

        //    RadNumericTextBox txtAmount = varGridEditableItem[pconst_grdAccountingInformation_Amount].Controls[0] as RadNumericTextBox;
        //    RadNumericTextBox txtExchangeRate = varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as RadNumericTextBox;
        //    TextBox txtBaseAmt = varGridEditableItem[pconst_grdAccountingInformation_BaseAmount].Controls[0] as TextBox;
        //    txtBaseAmt.Text = (Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAmount.Text.Trim()) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim())).ToString();
        //}

        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((varGridEditableItem[pconst_grdAccountingInformation_IsCapital].Controls[0] as CheckBox).Checked == true)
            {
                // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Asset_Account), 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                 ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
                 (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()),
                 out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                 (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
                 BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);
            }
            else
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))), 0, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Four);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
                (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()),
                out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
                BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);
            }
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = (My_DataRow["CurrencyID"].ToString() == "" || My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID.ToString() : My_DataRow["CurrencyID"].ToString());
            (varGridEditableItem[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["AllowOtherCurrency"].ToString() == "" ? "false" : My_DataRow["AllowOtherCurrency"].ToString());
            (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());
            // (varGridEditableItem[pconst_grdAccountingInformation_CostCenterMandatory].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["CostCenterMandatory"].ToString() == "" ? "false" : My_DataRow["CostCenterMandatory"].ToString());
            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
            {
                (varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
            }
            if (Convert.ToByte((varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_ExchangeRate].HeaderStyle.Font.Italic = true;
            }
            else
            {
                (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
            }

            if (((varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdAccountingInformation, (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;

        }


        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            hdfBankID.Value = "";
            hdfCashID.Value = "";
            cmbPayMode.Items.Clear();
            txtInstrumentNumber.Text = "";
            dtpInstrumentDate.SelectedDate = null;
            paymentMode();
            setEnableBankCash();
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            //txtBankCashCode.Text = "";
            //txtBankCashDescription.Text = "";
            //hdfBankID.Value = "";
            //hdfCashID.Value = "";
            // cmbPayMode.Items.Clear();
            //cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            txtInstrumentNumber.Text = "";
            dtpInstrumentDate.SelectedDate = null;
            //paymentMode();
            setEnableBankCash();
            Set_Focus_To_Next_Control(sender as Control);
        }

        private void paymentMode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Atribute_For_Search_Component_And_Link_Window();
            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbPayMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }


        protected void IsCapital_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((varGridEditableItem[pconst_grdAccountingInformation_IsCapital].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as RadNumericTextBox).Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
        }


        protected void chkIsPrepaymentExpense_CheckedChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdAccountingInformation_IsPrepaymentExpense].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox).Enabled = true;
                (varGridEditableItem[pconst_grdAccountingInformation_EndDate].FindControl("txtEndDate") as TextBox).Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox).Enabled = false;
                (varGridEditableItem[pconst_grdAccountingInformation_EndDate].FindControl("txtEndDate") as TextBox).Enabled = false;

                (varGridEditableItem[pconst_grdAccountingInformation_StartDate].FindControl("txtStartDate") as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_EndDate].FindControl("txtEndDate") as TextBox).Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox;
            TextBox txtBaseAmount = varGridEditableItem[pconst_grdAccountingInformation_BaseAmount].Controls[0] as TextBox;
            txtExchangeRate.Text = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                txtExchangeRate.ReadOnly = true;
                txtExchangeRate.BorderStyle = BorderStyle.None;
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpVoucherDate.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
                txtExchangeRate.BorderStyle = BorderStyle.Solid;
            }

            txtBaseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)) * Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text))).ToString());
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
        }

        protected void cmbPayCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

            hdfBankID.Value = "";
            hdfCashID.Value = "";
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";

            currencyChange();
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void cmbPaymentTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAccountingInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                return;
            }

            SetControlsAsPerPayementTo();
            Set_Focus_To_Next_Control(cmbPaymentTo);
        }
        private void ClearControlsAsPerPaymentToExceptOthers()
        {

            txtCustomerCode.Text = "";
            txtCustomerDescription.Text = "";
            hdfCustomerID.Value = "";
            rqvfCustomerCode.Enabled = false;
            imgbtnCustomerCode.Enabled = false;
            lblCustomerCode.Font.Bold = false;
            txtCustomerCode.ReadOnly = true;

            txtEmployeeCode.Text = "";
            txtEmployee.Text = "";
            hdfEmployeeID.Value = "";
            rqvfEmployee.Enabled = false;
            rqfvUsage.Enabled = false;
            imgbtnEmployee.Enabled = false;
            cmbUsage.Enabled = false;
            lblUsage.Font.Bold = false;
            cmbUsage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            lblEmployee.Font.Bold = false;
            txtEmployeeCode.ReadOnly = true;

            txtSupplierCode.Text = "";
            txtSupplier.Text = "";
            hdfSupplierID.Value = "";
            rqvfSupplier.Enabled = false;
            imgbtnSupplier.Enabled = false;
            lblSupplier.Font.Bold = false;
            txtSupplierCode.ReadOnly = true;

            txtSalesPersonCode.Text = "";
            txtSalesPerson.Text = "";
            hdfSalesPersonID.Value = "";
            rqfvSalesPerson.Enabled = false;
            txtSalesPersonCode.ReadOnly = true;
            imgbtnSalesPersonCode.Enabled = false;
            lblSalesPerson.Font.Bold = false;

            //cmbPayCurrency.SelectedValue = "0";
            //txtExchangeRate.Text = "";
            //txtPayAmount.Text = "";

            //trCustomer.Attributes.Add("style", "display:none");
            //trEmployee.Attributes.Add("style", "display:none");
            //trSupplier.Attributes.Add("style", "display:none");

            //trCustomer.Visible = false;
            //trEmployee.Visible = false;
            //trSupplier.Visible = false;
        }
        protected void SetControlsAsPerPayementTo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Others))
            {
                ClearControlsAsPerPaymentToExceptOthers();

                rqfvPayee.Enabled = true;
                lblPayee.Font.Bold = true;

                chkIsPreExpense.Enabled = true;
                lnkbtnCostCenterDetail.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayee);

            }
            else if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
            {
                ClearControlsAsPerPaymentToExceptOthers();
                //trCustomer.Attributes.Remove("style");
                //trCustomer.Attributes.Add("style", "display:block");

                rqvfCustomerCode.Enabled = true;
                lblCustomerCode.Font.Bold = true;

                rqfvPayee.Enabled = false;
                lblPayee.Font.Bold = false;
                txtPayee.Text = "";

                lblSalesPerson.Font.Bold = true;
                rqfvSalesPerson.Enabled = true;

                chkIsPreExpense.Checked = false;
                chkIsPreExpense.Enabled = false;
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    if (Convert.ToByte(ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {

                        txtCustomerCode.ReadOnly = false;
                        imgbtnCustomerCode.Enabled = true;

                        txtSalesPersonCode.ReadOnly = false;
                        imgbtnSalesPersonCode.Enabled = true;

                    }
                    else
                    {
                        txtCustomerCode.ReadOnly = true;
                        imgbtnCustomerCode.Enabled = false;

                        txtSalesPersonCode.ReadOnly = true;
                        imgbtnSalesPersonCode.Enabled = false;
                    }
                }
                else
                {
                    txtCustomerCode.ReadOnly = false;
                    imgbtnCustomerCode.Enabled = true;

                    txtSalesPersonCode.ReadOnly = false;
                    imgbtnSalesPersonCode.Enabled = true;
                }
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee))
            {
                ClearControlsAsPerPaymentToExceptOthers();
                //trEmployee.Attributes.Remove("style");
                //trEmployee.Attributes.Add("style", "display:block");

                rqvfEmployee.Enabled = true;
                lblEmployee.Font.Bold = true;
                rqfvUsage.Enabled = true;
                rqfvPayee.Enabled = false;
                lblPayee.Font.Bold = false;
                txtPayee.Text = "";


                chkIsPreExpense.Checked = false;
                chkIsPreExpense.Enabled = false;
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    if (Convert.ToByte(ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {

                        txtEmployeeCode.ReadOnly = false;
                        imgbtnEmployee.Enabled = true;
                        cmbUsage.Enabled = true;
                        lblUsage.Font.Bold = true;
                        cmbUsage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    }
                    else
                    {
                        txtEmployeeCode.ReadOnly = true;
                        imgbtnEmployee.Enabled = false;
                        cmbUsage.Enabled = false;
                        lblUsage.Font.Bold = false;
                        cmbUsage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    }
                }
                else
                {
                    txtEmployeeCode.ReadOnly = false;
                    imgbtnEmployee.Enabled = true;
                    cmbUsage.Enabled = true;
                    lblUsage.Font.Bold = true;
                    cmbUsage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier))
            {
                ClearControlsAsPerPaymentToExceptOthers();
                //trSupplier.Attributes.Remove("style");
                //trSupplier.Attributes.Add("style", "display:block");

                rqvfSupplier.Enabled = true;
                lblSupplier.Font.Bold = true;

                rqfvPayee.Enabled = false;
                lblPayee.Font.Bold = false;
                txtPayee.Text = "";


                chkIsPreExpense.Checked = false;
                chkIsPreExpense.Enabled = false;
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    if (Convert.ToByte(ViewState["StatusID"]) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {

                        txtSupplierCode.ReadOnly = false;
                        imgbtnSupplier.Enabled = true;
                    }
                    else
                    {
                        txtSupplierCode.ReadOnly = true;
                        imgbtnSupplier.Enabled = false;
                    }
                }
                else
                {
                    txtSupplierCode.ReadOnly = false;
                    imgbtnSupplier.Enabled = true;
                }

                lnkbtnCostCenterDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplier);
            }
            else
            {

                ClearControlsAsPerPaymentToExceptOthers();
                txtPayee.Text = "";
                chkIsPreExpense.Enabled = true;

                lnkbtnCostCenterDetail.Enabled = false;

            }
            ViewState["PaymentTo"] = cmbPaymentTo.SelectedValue;
        }

        private void setEnableBankCash()
        {
            if ((Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank)))
            {
                txtInstrumentNumber.Enabled = true;
                dtpInstrumentDate.Enabled = true;
                txtBankCharges.Enabled = true;
                if (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    lblBankCash.Font.Bold = false;
                    rqfvBankCash.Enabled = false;
                    lblInstrumentDate.Font.Bold = false;
                    lblInstrumentNumber.Font.Bold = false;
                    rqfvInstrumentNumber.Enabled = false;
                    rqfvInstrumentDate.Enabled = false;
                    txtInstrumentNumber.Enabled = false;
                    dtpInstrumentDate.Enabled = false;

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

                }

            }
            else
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    lblBankCash.Font.Bold = true;
                    rqfvBankCash.Enabled = true;
                }
                else
                {
                    lblBankCash.Font.Bold = false;
                    rqfvBankCash.Enabled = false;
                }
                lblInstrumentDate.Font.Bold = false;
                lblInstrumentNumber.Font.Bold = false;
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                txtInstrumentNumber.Enabled = false;
                dtpInstrumentDate.Enabled = false;

                txtBankCharges.Text = "";
                txtBankCharges.Enabled = false;

            }


            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //    Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblSundryPaymentNumber.Font.Bold = true;
                rqfvSundryPaymentNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblSundryPaymentNumber.Font.Bold = false;
                rqfvSundryPaymentNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingType);
        }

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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSundryPaymentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                }
                else if (txtSundryPaymentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSundryPaymentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
            }
            else if (sender == txtSundryPaymentNumber || sender == imgbtnSundryPaymentNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSundryPaymentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }
            }
            else if (sender == dtpVoucherDate)
            {
                if (dtpVoucherDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Supplier) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }
            }

            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Supplier) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                //else if (txtAdjustmentAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAdjustmentAmount);
                //}
                //else if (txtTotalDiscountAmount.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalDiscountAmount);
                //}
                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }
            }
            else if (sender == cmbPaymentTo)
            {
                if (cmbPaymentTo.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentTo);
                }
                else if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Supplier) && txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerCode.Text == "" && lblCustomerCode.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Supplier) && txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtEmployeeCode.Text == "" && lblEmployee.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Supplier) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtSupplierCode.Text == "" && lblSupplier.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (txtPayee.Text == "" && lblPayee.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayee);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtPaymentTypeCode || sender == imgbtnPaymentTypeCode)
            {
                if (txtPaymentTypeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaymentTypeCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomerCode)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtEmployeeCode || sender == imgbtnEmployee)
            {
                if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtSupplierCode || sender == imgbtnSupplier)
            {
                if (txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == cmbPayCurrency)
            {
                if (cmbPayCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtExchangeRate)
            {
                if (txtExchangeRate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtPayAmount)
            {
                if (txtPayAmount.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                }
                else if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == cmbPaymentRoute)
            {
                if (cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                }
                else if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }

            }
            else if (sender == txtBankCashCode || sender == imgbtnBankCashCode)
            {
                if (txtBankCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                }
                else if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }


            }
            else if (sender == cmbPayMode)
            {
                if (cmbPayMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayMode);
                }
                else if (txtInstrumentNumber.Text == "" && txtInstrumentNumber.Enabled)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                }
                else if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }

                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }
            }
            else if (sender == dtpInstrumentDate)
            {
                if (dtpInstrumentDate.SelectedDate == null && dtpInstrumentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                }
                else if (txtSalesPersonCode.Text == "" && lblSalesPerson.Font.Bold == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                ViewState["ImageButtonClicked"] = false;
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                cmbPayCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                currencyChange();
                Set_Focus_To_Next_Control((sender as Control));
            }
            else
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
            }
        }

        #region Search_PaymentType

        private void Search_PaymentType()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfPaymentTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtPaymentTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtPaymentTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfPaymentTypeID.Value = "";
                txtPaymentTypeCode.Text = "";
                txtPaymentTypeDescription.Text = "";
            }
        }

        #endregion

        protected void txtPaymentTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtPaymentTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaymentTypeCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType, txtPaymentTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfPaymentTypeID.Value = My_DataRow["ID"].ToString();
            txtPaymentTypeCode.Text = My_DataRow["Code"].ToString();
            txtPaymentTypeDescription.Text = My_DataRow["Description"].ToString();

            Set_Focus_To_Next_Control(txtPaymentTypeCode);
        }

        protected void txtProcessedReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtProcessedReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessedReversalNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, txtProcessedReversalNumber.Text, BL_Common.Common.Enum_SituationID.Seventeen);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtProcessedReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();

                ViewState["Search_From_TextChange"] = true;
                txtSundryPaymentNumber.Text = "";

                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessedReversalNumber);
        }

        protected void txtPayAmount_TextChanged(object sender, EventArgs e)
        {
            txtPaymentAmtLocal.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())))));
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            txtPaymentAmtLocal.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())))));
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtBankCharges_TextChanged(object sender, EventArgs e)
        {
            txtNetPayment.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) + Convert.ToDecimal(txtBankCharges.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankCharges.Text))));
        }

        private void CalculateLocalAmount()
        {

            txtPaymentAmtLocal.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString((Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())))));

        }


        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value != "")
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, txtSalesPersonCode.Text.Trim(), 0, 0, Convert.ToDateTime(txtVoucherDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVoucherDate.Text))), Convert.ToByte(BL_Common.Common.Enum_SituationID.Four));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalesPersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesPersonCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfSalesPersonID.Value = My_DataRow["ID"].ToString();
                txtSalesPersonCode.Text = My_DataRow["Code"].ToString();
                txtSalesPerson.Text = My_DataRow["Description"].ToString();
                if (hdfSalesPersonID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                txtBankCashCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPayCurrency);
                return;
            }

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbPaymentRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false,
                        //Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), 
                        Convert.ToByte(objLogin_Information.LocalCurrencyID),
                        BL_Common.Common.Enum_SituationID.None);
                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }
                else
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(),
                        //Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), 
                        Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                if (cmbPaymentTo.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        Set_Focus_To_Next_Control(sender as Control);
                    }
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }

            if (hdfCustomerID.Value != "")
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                cmbPayCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                currencyChange();

                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];

                    txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtSundryPaymentNumber.Text = ViewState["SundryPaymentNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SundryPaymentNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SundryPaymentNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["SundryPaymentNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["SundryPaymentNo"];
                                }
                            }
                            ViewState["SundryPaymentNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbPaymentTo.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                Set_Grid_Value_From_DataSet(0, 0, true);

                                SetControlsAsPerPayementTo();
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment)] = null;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentTo);
                            }
                            else
                            {

                                cmbPaymentTo.SelectedValue = ViewState["PaymentTo"].ToString();

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentTo);
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent_Grid.Length == 1)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                            }

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSundryPaymentNumber.ID.ToString())
                                        {
                                            //varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtSundryPaymentNumber);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                            if (txtSundryPaymentNumber.Text != "")
                                            {
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtProcessedReversalNumber.ID.ToString())
                                        {
                                            Clear_Page_Control();
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtProcessedReversalNumber);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);

                                            ViewState["Search_From_TextChange"] = true;

                                            txtSundryPaymentNumber.Text = "";
                                            //txtReversalNumber.Text = "";
                                            if (txtProcessedReversalNumber.Text != "")
                                            {
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessedReversalNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankID);
                                            varControlArrayList.Add(txtBankCashCode);
                                            varControlArrayList.Add(txtBankCashDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtBankCashCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesPersonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesPersonID);
                                            varControlArrayList.Add(txtSalesPersonCode);
                                            varControlArrayList.Add(txtSalesPerson);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSalesPersonID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesPersonCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            cmbPayCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                            currencyChange();
                                            //Set_Focus_To_Next_Control(cmbUsage);
                                            if (hdfEmployeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUsage);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCashID);
                                            varControlArrayList.Add(txtBankCashCode);
                                            varControlArrayList.Add(txtBankCashDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtBankCashCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(cmbPayCurrency);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            currencyChange();
                                            Set_Focus_To_Next_Control(txtCustomerCode);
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

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPaymentTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPaymentTypeID);
                                            varControlArrayList.Add(txtPaymentTypeCode);
                                            varControlArrayList.Add(txtPaymentTypeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtPaymentTypeCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID, false);
                                        //if (hdfSearchComponent.Value != "")
                                        //{
                                        //if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                        //{
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                        if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_GeneralLedgerAccountCode)
                                        {
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CostCenterMandatory].Controls[0] as CheckBox);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_AllowOtherCurrency].Controls[0] as CheckBox).Checked == false)
                                            {
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                                            }
                                            else
                                            {
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                                            }
                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
                                            {
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(Convert.ToDecimal(BL_Common.Common.Const_Local_Exchange_Rate)));
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                            }
                                            else if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                            {
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToString(BL_Common.Common.Const_Local_Exchange_Rate));
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                            }
                                            else
                                            {
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text);
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = false;
                                                ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                            }
                                            if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                                                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdAccountingInformation, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                        Session["grdAccountingInformation_Row"] = null;
                                        //}
                                        //}
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        varControlArrayList.Add(hdfSupplierID);
                                        varControlArrayList.Add(txtSupplierCode);
                                        varControlArrayList.Add(txtSupplier);
                                        varControlArrayList.Add(cmbPayCurrency);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_13, varSearchComponent.Length);
                                        currencyChange();
                                        Set_Focus_To_Next_Control(txtSupplierCode);
                                        cmbPayCurrency.Enabled = false;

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
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        // case when payment to custmomer

        protected void lnkbtnCostCenter_Click(object sender, EventArgs e)
        {

            if (hdfCustomerID.Value == "" && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                return;
            }
            if (hdfEmployeeID.Value == "" && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee))
            {
                ajxmngr.Alert("Please Provide Employee");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            if (hdfSupplierID.Value == "" && Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier))
            {
                ajxmngr.Alert("Please Provide Supplier");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }

            if (txtPayAmount.Text == "")
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerDescription.Text.Trim()).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) + "',0,false)", true);
            }
            if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtEmployeeCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtEmployee.Text.Trim()).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) + "',0,false)", true);
            }
            if (Convert.ToByte(cmbPaymentTo.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier))
            {
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtSupplierCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtSupplier.Text.Trim()).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) + "',0,false)", true);
            }

        }

        // case when payment to others
        // cost center related code......

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAccountID, varSundryPaymentDetailID;
            byte varDebitCreditID, varCurrencyID;
            decimal varAmount, varExchangeRate;

            varAccountID = Convert.ToInt32((item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            varAmount = Convert.ToDecimal((item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text));
            varSundryPaymentDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text);
            varDebitCreditID = Convert.ToByte((item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue);
            varCurrencyID = Convert.ToByte((item[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue);
            varExchangeRate = Convert.ToDecimal((item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox).Text));

            if (varAccountID == 0)
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());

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
            else if (varCurrencyID == 0)
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadComboBox));
                return;
            }
            else if (varExchangeRate == 0)
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_ExchangeRate].Controls[0] as TextBox));
                return;
            }
            else if (varAmount == 0)
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                return;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varSundryPaymentDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + varDebitCreditID + ",false)", true);
        }
        //>>>>>>.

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
                ajxmngr.Alert(ex.Message);
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            cmbPayCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            currencyChange();
            //Set_Focus_To_Next_Control((sender as Control));

            if (hdfEmployeeID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUsage);
            }
        }

        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();
            cmbPayCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            currencyChange();
            Set_Focus_To_Next_Control((sender as Control));
            if (hdfSupplierID.Value == "")
            { cmbPayCurrency.Enabled = true; }
            else
            { cmbPayCurrency.Enabled = false; }

        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, txtSundryPaymentNumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.SundryPayment_Reversal);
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
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            byte varReturnValue2 = 0;
            decimal PaymentLimit = 0;
            string varErrormessage = "";
            varReturnValue2 = (objWS_Account.Check_PM_ACC_TSundryPayment_SavingValidation(
                Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString()), Convert.ToInt32(BL_Common.Common.Enum_SituationID.Three), (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text)) * Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text))), out PaymentLimit, out varErrormessage));
            switch (varReturnValue2)
            {
                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three:
                    {
                        ajxmngr.Alert(varErrormessage);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
                        return;
                    }
                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed:
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InvoicePaymentAmount_exceed]["Description"].ToString() + PaymentLimit);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                        return;
                    }
                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                    {
                        ajxmngr.Alert(varErrormessage);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                        return;
                    }

            }
            if (varErrormessage != "")
            {
                ajxmngr.Alert(varErrormessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["pm_acc_TSundryPayment_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPaymentDetail].Rows.Count;
                    int varSundryPaymentID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPaymentDetail].Rows[pvarDataSet_RowCounter]["SundryPaymentID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPaymentDetail].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PM_ACC_TSundryPayment_Delete(varSundryPaymentID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["pm_acc_TSundryPayment_DataSet"] = Sql_MyDataSet;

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
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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

        protected void dtpVoucherDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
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
            if (dtpVoucherDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), Convert.ToInt32(objLogin_Information.LoginUserID), dtpVoucherDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpVoucherDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

    }
}
