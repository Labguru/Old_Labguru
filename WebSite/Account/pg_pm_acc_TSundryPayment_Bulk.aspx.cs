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
    public partial class pg_pm_acc_TSundryPayment_Bulk : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Admin objWS_Admin;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Finance objWS_Finance;

        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_pm_acc_TSundryPayment = 0;
        const byte pconstDataSet_Table_pm_acc_TSundryPaymentDetail = 0;

        const string pconst_grdAccountingInformation_Edit = "Edit";
        const string pconst_grdAccountingInformation_Delete = "Delete";
        const string pconst_grdAccountingInformation_SundryPaymentDetailID = "SundryPaymentDetailID";
        const string pconst_grdAccountingInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAccountingInformation_SundryPaymentID = "SundryPaymentID";
        const string pconst_grdAccountingInformation_PaymentToID = "PaymentToID#";
        const string pconst_grdAccountingInformation_Payee = "Payee";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdAccountingInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountingInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountingInformation_PartyID = "PartyID";
        const string pconst_grdAccountingInformation_PartyCode = "PartyCode";
        const string pconst_grdAccountingInformation_Party = "Party";
        const string pconst_grdAccountingInformation_UsageID = "UsageID";
        const string pconst_grdAccountingInformation_Amount = "Amount#";
        const string pconst_grdAccountingInformation_TotalAmount = "Amount";
        const string pconst_grdAccountingInformation_CreditDebitID = "CreditDebitID";
        const string pconst_grdAccountingInformation_BaseAmount = "BaseAmount";
        const string pconst_grdAccountingInformation_TotalBaseAmount = "BaseAmount";
        const string pconst_grdAccountingInformation_CostCenter = "CostCenter";
        const string pconst_grdAccountingInformation_Remark = "Remark";
        const string pconst_grdAccountingInformation_Remark1 = "Remark1";
        const string pconst_grdAccountingInformation_Createdby = "Createdby";
        const string pconst_grdAccountingInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountingInformation_ModificationDate = "ModificationDate";
        const string pconst_grdAccountingInformation_CurrencyID = "CurrencyID";

        const string pconst_grdCostCenterDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdCostCenterDetail_Delete = "Delete";
        const string pconst_grdCostCenterDetail_Amount = "Amount";

        const int pconst_grdAccountingInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountingInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountingInformation_ColIndex_SundryPaymentDetailID = 2;
        const int pconst_grdAccountingInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdAccountingInformation_ColIndex_SundryPaymentID = 4;
        const int pconst_grdAccountingInformation_ColIndex_PaymentToID = 5;
        const int pconst_grdAccountingInformation_ColIndex_Payee = 6;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountID = 7;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountCode = 8;
        const int pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccount = 9;
        const int pconst_grdAccountingInformation_ColIndex_PartyID = 10;
        const int pconst_grdAccountingInformation_ColIndex_PartyCode = 11;
        const int pconst_grdAccountingInformation_ColIndex_Party = 12;
        const int pconst_grdAccountingInformation_ColIndex_Usage = 13;
        const int pconst_grdAccountingInformation_ColIndex_Amount = 14;
        const int pconst_grdAccountingInformation_ColIndex_CreditDebitID = 15;
        const int pconst_grdAccountingInformation_ColIndex_BaseAmount = 16;
        const int pconst_grdAccountingInformation_ColIndex_CostCenter = 17;
        const int pconst_grdAccountingInformation_ColIndex_Remark = 18;
        const int pconst_grdAccountingInformation_ColIndex_Remark1 = 19;
        const int pconst_grdAccountingInformation_ColIndex_Createdby = 20;
        const int pconst_grdAccountingInformation_ColIndex_CreationDate = 21;
        const int pconst_grdAccountingInformation_ColIndex_ModifyBy = 22;
        const int pconst_grdAccountingInformation_ColIndex_ModificationDate = 23;
        const int pconst_grdAccountingInformation_ColIndex_CurrencyID = 24;


        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSundryPaymentNumber.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvVoucherDate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvPaymentRoute.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvPaymentAmount.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvBankCash.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvInstrumentDate.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString();
                rqfvInstrumentNumber.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString();
                rqfvPaymentMode.ErrorMessage = (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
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
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] = SQL_MyDataSet_MultiLanguage_Information;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblVoucherDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {//Allow Receipt/Voucher date Greater than 01/09/2017 Vivek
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
                //**

                decimal varPayAmount = (Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) * Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())));

                if (varPayAmount != Convert.ToDecimal(ViewState["TotalAmount"]))
                {
                    ajxmngr.Alert("Please Check Payment Amount And Amount Should Be Same.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {//Allow Receipt/Voucher date Greater than 01/09/2017 Vivek 
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountingInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0], pconst_grdAccountingInformation_PartyCode, pconst_grdAccountingInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAccountingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0], pconst_grdAccountingInformation_ColIndex_SundryPaymentID, pconst_grdAccountingInformation_ColIndex_Delete, false, pconst_grdAccountingInformation_ColIndex_PaymentToID, pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccountID, pconst_grdAccountingInformation_ColIndex_PartyID, pconst_grdAccountingInformation_ColIndex_Amount) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                /////***
                ////
                int varReturnValue = 0;

                objWS_Account = new WS_DentaSoft.WS_Account();
                varReturnValue = objWS_Account.hr_TEmployeeAdvance_Loan_SavingValidations(
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    objLogin_Information.LoginOrganizationUnitID, 0, objLogin_Information.LoginCompanyID, objLogin_Information.LoginReferenceID, Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString())),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                        {

                            ajxmngr.Alert("System Will Not Allow To Save As Bank/Cash Account Is Not Defined Or It Is Not Available In Login Company");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
                ////         
                /////***


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Delete]) == false)
                    {
                        int varSundryPaymentDetailID;
                        decimal varAmount;
                        varSundryPaymentDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_SundryPaymentDetailID]);
                        varAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1)]);
                        bool varIsExist = false;
                        varIsExist = objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory_new(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_GeneralLedgerAccountID]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSundryPaymentDetailID, false);
                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0 && varIsExist == true && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"].ToString()) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
                            {
                                //ajxmngr.Alert("Please Provide Cost Center");
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count == 0 && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"].ToString()) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
                            {
                                ajxmngr.Alert("Please Provide Cost Center");
                                //ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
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
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Tables[i.ToString()].Select("Delete = False").Length == 0 && varIsExist == true)
                            {
                                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                //ajxmngr.Alert("Please Provide Cost Center");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_CostCenter, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, varAmount, (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountingInformation_CreditDebitID, pconst_grdAccountingInformation_Amount.Remove(pconst_grdAccountingInformation_Amount.Length - 1), pconst_grdAccountingInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_Amount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }



                        if (Convert.ToInt16((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"].ToString()))) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) &&
                            BL_Common.Form_Common_Method.Check_Accountdefination_GL(
                    Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString())),
                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbPayCurrency.SelectedValue), 0,
                    Convert.ToDateTime(dtpVoucherDate.SelectedDate),
                    //Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance)
                    Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageID"].ToString())),
                    0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One)
                     )
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_PartyCode].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_PartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //// For Suppiler 30/08/2017
                        if (Convert.ToInt16((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"].ToString()))) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) &&
                            BL_Common.Form_Common_Method.Check_Accountdefination_GL(
                    Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString())),
                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0,
                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"].ToString())),
                     Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                    Convert.ToDateTime(dtpVoucherDate.SelectedDate),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                    0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One)
                     )
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_PartyCode].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountingInformation, i, pconst_grdAccountingInformation_PartyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    if (objWS_Account.Check_Acc_MGeneralLedgerAccount_CostCenter_Mandatory(Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_GeneralLedgerAccountID]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == true)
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
                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtSundryPaymentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpVoucherDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value= Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                hdfSalesPersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalesPersonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();
                cmbPayCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                currencyChange();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtPayAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayAmount"].ToString());
                cmbPaymentRoute.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                setBankCashSearch();
                paymentMode();
                setEnableReceiptRoute();
                InstrumentInformation();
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
                cmbPayMode.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();

                txtInstrumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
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
                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //Grid New Code

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblProcessedReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversedBy"].ToString();
                lblProcessedReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ProcessedReversedDate"].ToString());
                cmbPayCurrency.Enabled = false;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count.ToString());

                cmbNumberingType.Enabled = false;
                ActivateRelatedButtons();
                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] = null;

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
                    SQL_MyDataSet_Detail_Information = objWS_Account.Search_Detail_Information_Bulk(0, varReferenceID, varSundryPaymentID);

                    ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["pm_acc_TSundryPaymentDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtSundryPaymentNumber.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString());

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalesPersonCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesPerson.Text;


                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbPayCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PayAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;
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


                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString());
                }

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
                txtSundryPaymentNumber.Text = "";
                dtpVoucherDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                setBankCashSearch();
                hdfSalesPersonID.Value = "";
                txtSalesPersonCode.Text = "";
                txtSalesPerson.Text = "";
                dtpVoucherDate.Enabled = true;
                cmbPayCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfBankID.Value = "";
                txtBankCashCode.Text = "";
                txtBankCashDescription.Text = "";
                hdfCashID.Value = "";
                cmbPayMode.Items.Clear();
                cmbPayMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                paymentMode();
                InstrumentInformation();
                txtRemark.Text = "";

                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtBankDate.SelectedDate = null;
                txtPayAmount.Text = "";
                currencyChange();
                //Grid New Code
                ViewState["SundryPaymentID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SundryPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] = null;
                btnLanguage_Top.Attributes.Remove("onclick");
                btnLanguage.Attributes.Remove("onclick");
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;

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
                txtRecord_Top.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                cmbPayCurrency.Enabled = true;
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

                ActivateRelatedButtons();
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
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
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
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
        }
        #endregion

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            Fill_Combo();
            paymentMode();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbPaymentRoute.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
            cmbPayCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            Set_Value_To_DateTime_Controls();
            Search_PaymentType();
            ViewState["FromPageLoad"] = true;
            currencyChange();
            setBankCashSearch();
            InstrumentInformation();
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
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            Page page = HttpContext.Current.CurrentHandler as Page;
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank) &&
               Convert.ToByte(cmbPayMode.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + ",'" + ViewState["SundryPaymentID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, txtSundryPaymentNumber, txtSundryPaymentNumber.ID, imgbtnSundryPaymentNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalesPersonCode, txtSalesPersonCode.ID, imgbtnSalesPersonCode.ID, "", 0, "");
            if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (cmbPaymentRoute.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
        }

        protected void imgbtnSundryPaymentNumber_click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, txtSundryPaymentNumber.Text.Trim(), true, true, txtSundryPaymentNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, txtSundryPaymentNumber.Text, BL_Common.Common.Enum_SituationID.Ten);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtSundryPaymentNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            ViewState["ImageButtonClicked"] = false;
            if (hdfSundryPaymentID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSundryPaymentNumber);
            }
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnPaymentTypeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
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
                string varFormName = "SUNDRY PAYMENT BULK DOCUMENTS";
                int varFolderID = (int)BL_Common.Common.Enum_FolderID.SundryPayment_Bulk;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["SundryPaymentID"]) + " ,'" + Server.UrlEncode(varCode).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "','" + varFormName + "'," + varFolderID + ")");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Default_Value_In_Controls(true);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["SundryPaymentID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["PaymentTo"] = "";
                    Set_Validator_Error_Message();
                    cmbPaymentRoute.SelectedValue = "1";
                    cmbPaymentRoute_SelectedIndexChanged(null, null);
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
                    }
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    btnAccountEffect.Visible = false;
                    btnAccountEffect_Top.Visible = false;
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
                varError_Number = objWS_Account.PM_ACC_TSundryPayment_Insert_Bulk(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            1,
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtSundryPaymentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                            Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                            Convert.ToDecimal(txtPayAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                            objLogin_Information.NullDate,
                            txtInstrumentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                            0,
                            0,
                            0,
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, varFromProcess, (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet))),
                            ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Copy()),
                       out varTransactionnumberout);

                if (varError_Number == 0)
                {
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
                varError_Number = objWS_Account.PM_ACC_TSundryPayment_Update_Bulk(
                        Convert.ToInt32(ViewState["SundryPaymentID"]),
                        Convert.ToInt32(ViewState["ReferenceID"]), txtSundryPaymentNumber.Text,
                        Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                        Convert.ToDecimal(txtPayAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())),
                        Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToByte(cmbPayMode.SelectedValue == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                        objLogin_Information.NullDate,
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                        0, 0, 0,
                        txtRemark.Text.Trim(),
                        (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, varFromProcess, (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Copy()),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet))),
                        ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] as DataSet).Copy())
                        );

                if (varError_Number == 0)
                {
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varSundryPaymentID = 0;
                        int varError_Number = 0;
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true, false, sender);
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
                            varError_Number = Insert_Record(true, false, out varSundryPaymentID, sender);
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
                    SearchResult = objWS_Account.PM_ACC_TSundryPayment_Search_Bulk(
                   0,
                   0,
                   0, 0,
                   txtSundryPaymentNumber.Text.Trim(),
                   objLogin_Information.NullDate,
                   "", objLogin_Information.NullDate, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.PM_ACC_TSundryPayment_Search_Bulk(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0,
                       1,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtSundryPaymentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpVoucherDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVoucherDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        objLogin_Information.NullDate,
                        "",
                        objLogin_Information.NullDate,
                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                        Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue),
                        Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToByte(cmbPayMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayMode.SelectedValue),
                        objLogin_Information.NullDate,
                        txtInstrumentNumber.Text.Trim(),
                        Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                        txtRemark.Text.Trim(), "", "", out Sql_MyDataSet,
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            WS_DentaSoft.WS_Account objWS_Account;
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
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
                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["pm_acc_TSundryPayment_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows.Count;

                    int varDeletedSundryPaymentID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["SundryPaymentID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_pm_acc_TSundryPayment].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);


                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.Sundry_Payment_Bulk_Delete(varDeletedSundryPaymentID, varReferenceID);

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

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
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
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }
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
                    cmbPaymentRoute.SelectedValue = "1";
                    cmbPaymentRoute_SelectedIndexChanged(null, null);
                    cmbPayCurrency.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

                }

                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAccountingInformation, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_BaseAmount, pconst_grdAccountingInformation_BaseAmount, pconst_grdAccountingInformation_CreationDate, pconst_grdAccountingInformation_ModificationDate);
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


                //(item[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountingInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountingInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
                {
                    (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else
                {
                    (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    (item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).SelectedValue = "0";
                }
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAccountingInformation_BaseAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit));

                if (Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                }
                else if (Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
                }
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), (item[pconst_grdAccountingInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox), (item[pconst_grdAccountingInformation_Remark].Controls[0] as TextBox));
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text);

                ViewState["RowIndex"] = grdAccountingInformation.Items.Count;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdAccountingInformation, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_Amount, pconst_grdAccountingInformation_BaseAmount, pconst_grdAccountingInformation_CreationDate, pconst_grdAccountingInformation_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdAccountingInformation_PaymentToID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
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

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPaymentTo_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPartyCodeChange_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralaccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountingInformation.Columns[pconst_grdAccountingInformation_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountingInformation.ID);


                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAccountingInformation_BaseAmount].Controls[0] as TextBox));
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
                    //<<**>> Add here
                    if (grdAccountingInformation.EditItems.Count != 0 || grdAccountingInformation.MasterTableView.IsItemInserted == true)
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
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["pm_acc_TSundryPaymentDetail"];
                ViewState["pm_acc_TSundryPaymentDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdAccountingInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            if ((ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["pm_acc_TSundryPaymentDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdAccountingInformation_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdAccountingInformation_TotalAmount]);
                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdAccountingInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                ViewState["TotalAmount"] = varTotalAmount;
            }

        }
        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdAccountingInformation_PaymentToID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_PaymentToID);
                    ajxmngr.Alert("Please Select Payment To.");
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_Amount, false);
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_PartyCode)
                {
                    ajxmngr.Alert("Please Provide Party Code");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_PartyCode, false);
                }

                if (varColumnUniqueName == pconst_grdAccountingInformation_Payee)
                {
                    ajxmngr.Alert("Please Provide Payee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_Payee, false);
                }
                if (varColumnUniqueName == pconst_grdAccountingInformation_GeneralLedgerAccountCode)
                {
                    ajxmngr.Alert("Pelase Provide General Ledger.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_GeneralLedgerAccountCode, false);
                }
                if (varColumnUniqueName == pconst_grdAccountingInformation_UsageID)
                {
                    ajxmngr.Alert("Pelase Provide Usage.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountingInformation, varItemIndex, pconst_grdAccountingInformation_UsageID, false);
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
                    GridEditableItem item = (GridEditableItem)e.Item;
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);


                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    if (e.Canceled == false)
                    {
                        if (e.Canceled == false && Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                        {
                            if ((item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).SelectedValue == "0")
                            {
                                varCompulsary_Column_UniqueName = pconst_grdAccountingInformation_UsageID;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                        if (e.Canceled == false && Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
                        {
                            if ((item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text == "")
                            {
                                varCompulsary_Column_UniqueName = pconst_grdAccountingInformation_PartyCode;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                        else
                        {
                            if (e.Canceled == false && (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).Text == "")
                            {
                                varCompulsary_Column_UniqueName = pconst_grdAccountingInformation_Payee;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                            if (e.Canceled == false && (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text == "")
                            {
                                varCompulsary_Column_UniqueName = pconst_grdAccountingInformation_GeneralLedgerAccountCode;
                                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                e.Canceled = true;
                            }
                        }
                    }


                    if (e.Canceled == false)
                    {
                        ViewState["Detail_Info_Changed"] = true;
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdAccountingInformation_Delete] = false;
                            DataSet_Row[pconst_grdAccountingInformation_SundryPaymentDetailID] = 0;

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


        protected void txtGeneralaccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if ((varGridEditableItem[pconst_grdAccountingInformation_IsCapital].Controls[0] as CheckBox).Checked == true)
            //{
            //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            //     ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
            //     (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()),
            //     out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
            //     (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
            //     BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);
            //}
            //else
            //{
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
            (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_GeneralLedgerAccountCode.ToString()),
            out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
            (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
            BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others, false, 0, 0, 0);
            //}
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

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
        protected void txtPartyCodeChange_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            if (Convert.ToBoolean((varGridEditableItem[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue == "0"))
            {
                ajxmngr.Alert("Please select Payment To.");
                (varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox));
                return;
            }
            if (Convert.ToInt16((varGridEditableItem[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), out My_DataRow);
                (varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox));
                }
            }
            else if (Convert.ToInt16((varGridEditableItem[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString(), false, false, false, 0, 0);
                (varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                }
            }
            else if (Convert.ToInt16((varGridEditableItem[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), out My_DataRow);
                (varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(My_DataRow["CurrencyID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ? objLogin_Information.LocalCurrencyID : My_DataRow["CurrencyID"]);
                ViewState["CurrencyID"] = (varGridEditableItem[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadNumericTextBox).Text;

                if ((varGridEditableItem[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;

        }
        private void setEnableReceiptMode()
        {
            if (Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque) || Convert.ToByte(cmbPayMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft))
            {
                rqfvInstrumentNumber.Enabled = true;
                rqfvInstrumentDate.Enabled = true;
                lblInstrumentNumber.Font.Bold = true;
                lblInstrumentDate.Font.Bold = true;
                txtInstrumentNumber.ReadOnly = false;
                dtpInstrumentDate.Enabled = true;
            }
            else
            {
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                txtInstrumentNumber.ReadOnly = true;
                dtpInstrumentDate.Enabled = false;
            }
        }
        protected void InstrumentInformation()
        {
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                setEnableReceiptMode();
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;

            }
            else
            {
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                rqfvInstrumentNumber.Enabled = false;
                rqfvInstrumentDate.Enabled = false;
                txtInstrumentNumber.ReadOnly = true;
                dtpInstrumentDate.Enabled = false;
                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
            }
        }
        private void setEnableReceiptRoute()
        {
            if (cmbPaymentRoute.SelectedValue == "" || cmbPaymentRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtBankCashCode.ReadOnly = true;
                rqfvBankCash.Enabled = false;
                imgbtnBankCashCode.Enabled = false;
                lblBankCash.Font.Bold = false;
            }
            else
            {
                txtBankCashCode.ReadOnly = false;
                imgbtnBankCashCode.Enabled = true;
                rqfvBankCash.Enabled = true;
                lblBankCash.Font.Bold = true;
            }


        }
        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            paymentMode();
            InstrumentInformation();
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            hdfCashID.Value = "";
            hdfBankID.Value = "";
            setEnableReceiptRoute();
            setBankCashSearch();
            setEnableReceiptMode();
            Set_Focus_To_Next_Control(cmbPaymentRoute);
        }
        private void setBankCashSearch()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbPaymentRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
        }
        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            InstrumentInformation();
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

            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
            }
            else if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountingInformation_PartyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdAccountingInformation.ID);
            }

            if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

            }
            else
            {
                (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }

            if (Convert.ToInt16((sender as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
            {
                (item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).Enabled = true;
            }
            else
            {
                (item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdAccountingInformation_UsageID].Controls[0] as RadComboBox).SelectedValue = "0";
            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
            }
            (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text = "";
            (item[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text = "";
            (item[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text = "0";
            (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "0";
            (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            (item[pconst_grdAccountingInformation_Payee].Controls[0] as TextBox).Text = "";
        }
        private void ClearControlsAsPerPaymentToExceptOthers()
        {

            txtSalesPersonCode.Text = "";
            txtSalesPerson.Text = "";
            hdfSalesPersonID.Value = "";
            rqfvSalesPerson.Enabled = false;
            txtSalesPersonCode.ReadOnly = true;
            imgbtnSalesPersonCode.Enabled = false;
            lblSalesPerson.Font.Bold = false;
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
        #region Search_PaymentType

        private void Search_PaymentType()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.SundryPaymentType, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out SQL_MyDataAdapter, out Sql_MyDataSet);
        }
        #endregion
        protected void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            Set_Focus_To_Next_Control(sender as Control);
        }
        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value != "")
            {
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
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false, Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                }
                else
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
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

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void dsPaymentToID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPaymentToID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.SundryPayment_BulkOther, false, true);
        }


        protected void dsUsageID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.SundryPayment_BulkOther, false, true);


            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, (BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition), objLogin_Information.LoginLanguageID, true);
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];

                    txtPartyCodeChange_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), e);
                }
                else if (Convert.ToInt16(varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];

                    txtPartyCodeChange_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), e);
                }
                else if (Convert.ToInt16(varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];

                    txtPartyCodeChange_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox), e);
                }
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), (ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbPaymentTo.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAccountingInformation.ID.ToString(), false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk)] = null;
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentTo);
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSundryPaymentNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtSundryPaymentNumber);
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
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_PartyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Party].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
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

                                            //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);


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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesPersonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesPersonID);
                                            varControlArrayList.Add(txtSalesPersonCode);
                                            varControlArrayList.Add(txtSalesPerson);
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
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_PartyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Party].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAccountingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountingInformation_PartyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Party].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_CurrencyID].Controls[0] as RadNumericTextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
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
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varPartyID;
            varPartyID = Convert.ToInt32((item[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text);
            if (varPartyID == 0)
            {
                ajxmngr.Alert("Please Provide Party Code.");
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                return;
            }
            if (txtPayAmount.Text == "")
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayAmount);
                return;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(0," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Convert.ToDecimal(txtPayAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtPayAmount.Text.Trim())) + "',0,false)", true);
        }
        // case when payment to others
        // cost center related code......

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varSundryPaymentDetailID, varPartyID, varAccountID;
            byte varDebitCreditID;
            decimal varAmount;
            varAmount = Convert.ToDecimal((item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox).Text));
            varSundryPaymentDetailID = Convert.ToInt32((item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_SundryPaymentDetailID].Controls[0] as RadNumericTextBox).Text);
            varDebitCreditID = Convert.ToByte((item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue);
            varPartyID = Convert.ToInt32((item[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_PartyID].Controls[0] as RadNumericTextBox).Text);
            varAccountID = Convert.ToInt32((item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAccountingInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
            if (Convert.ToInt16((item[pconst_grdAccountingInformation_PaymentToID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SundryReceipt_Others))
            {
                if (varAccountID == 0)
                {
                    ajxmngr.Alert("Please Provide Account Code.");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                    }
                    return;
                }
                if (varAmount == 0)
                {
                    ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                    return;
                }

                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varSundryPaymentDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + varDebitCreditID + ",false)", true);

            }
            else if (varPartyID == 0)
            {
                ajxmngr.Alert("Please Provide Party Code.");
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox));
                }
                return;
            }
            if (varAmount == 0)
            {
                ajxmngr.Alert((ViewState["pm_acc_TSundryPayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAccountingInformation_Amount].Controls[0] as TextBox));
                return;
            }

            Page page1 = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page1, page1.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk) + "," + Convert.ToInt32(ViewState["SundryPaymentID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varSundryPaymentDetailID + ",'" + Server.UrlEncode((item[pconst_grdAccountingInformation_PartyCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdAccountingInformation_Party].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + varAmount + "'," + varDebitCreditID + ",false)", true);
        }
        //>>>>>>.
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, txtSundryPaymentNumber.Text, 0);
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
            if (dtpVoucherDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk), Convert.ToInt32(objLogin_Information.LoginUserID), dtpVoucherDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
